using Google.Cloud.Storage.V1;

namespace SamTracks.Services
{
    public class StorageService
    {
        private readonly StorageClient? _client;
        private readonly string _bucket;
        private readonly ILogger<StorageService> _logger;

        public StorageService(IConfiguration config, ILogger<StorageService> logger)
        {
            _logger = logger;
            _bucket = config["Firebase:StorageBucket"] ?? string.Empty;

            try
            {
                _client = StorageClient.Create();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to create Storage client.");
            }
        }

        public async Task<string> UploadFileAsync(IFormFile file, string folder)
        {
            if (_client == null)
            {
                _logger.LogError("StorageClient is null — Firebase Storage not initialized.");
                return string.Empty;
            }

            if (string.IsNullOrEmpty(_bucket))
            {
                _logger.LogError("Firebase:StorageBucket is not configured in appsettings.json.");
                return string.Empty;
            }

            _logger.LogInformation("Upload starting: file='{File}' size={Size} folder='{Folder}' bucket='{Bucket}'",
                file.FileName, file.Length, folder, _bucket);

            try
            {
                var ext = Path.GetExtension(file.FileName);
                var objectName = $"{folder}/{Guid.NewGuid()}{ext}";

                _logger.LogInformation("Uploading to object name: '{ObjectName}'", objectName);

                using var stream = file.OpenReadStream();
                var result = await _client.UploadObjectAsync(
                    bucket: _bucket,
                    objectName: objectName,
                    contentType: file.ContentType,
                    source: stream
                );

                _logger.LogInformation("Upload succeeded. GCS result name: '{Name}'", result.Name);

                var encodedName = objectName.Replace("/", "%2F");
                var url = $"https://firebasestorage.googleapis.com/v0/b/{_bucket}/o/{encodedName}?alt=media";
                _logger.LogInformation("Download URL: {Url}", url);
                return url;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Upload FAILED for file='{File}' folder='{Folder}'. Exception: {Message}",
                    file.FileName, folder, ex.Message);
                return string.Empty;
            }
        }

        public async Task DeleteFileAsync(string fileUrl)
        {
            if (_client == null || string.IsNullOrEmpty(fileUrl)) return;

            try
            {
                // Handle Firebase Storage URL: .../o/ENCODED_NAME?alt=media
                string objectName;
                var firebasePrefix = $"https://firebasestorage.googleapis.com/v0/b/{_bucket}/o/";
                var legacyPrefix = $"https://storage.googleapis.com/{_bucket}/";

                if (fileUrl.StartsWith(firebasePrefix))
                {
                    var encoded = fileUrl.Substring(firebasePrefix.Length);
                    var qMark = encoded.IndexOf('?');
                    if (qMark >= 0) encoded = encoded.Substring(0, qMark);
                    objectName = Uri.UnescapeDataString(encoded);
                }
                else if (fileUrl.StartsWith(legacyPrefix))
                {
                    objectName = fileUrl.Substring(legacyPrefix.Length);
                }
                else return;

                await _client.DeleteObjectAsync(_bucket, objectName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to delete file: {Url}", fileUrl);
            }
        }

        public async Task<List<string>> UploadMultipleAsync(List<IFormFile> files, string folder)
        {
            var urls = new List<string>();
            foreach (var file in files.Where(f => f.Length > 0))
            {
                var url = await UploadFileAsync(file, folder);
                if (!string.IsNullOrEmpty(url)) urls.Add(url);
            }
            return urls;
        }
    }
}
