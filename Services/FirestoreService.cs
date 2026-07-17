using Google.Cloud.Firestore;

namespace SamTracks.Services
{
    public class FirestoreService
    {
        private readonly FirestoreDb? _db;
        private readonly ILogger<FirestoreService> _logger;

        public FirestoreService(IConfiguration config, ILogger<FirestoreService> logger)
        {
            _logger = logger;
            var projectId = config["Firebase:ProjectId"];
            var keyPath = config["Firebase:ServiceAccountKeyPath"] ?? "firebase/serviceAccountKey.json";
            var fullPath = Path.Combine(Directory.GetCurrentDirectory(), keyPath);

            try
            {
                if (File.Exists(fullPath))
                {
                    Environment.SetEnvironmentVariable("GOOGLE_APPLICATION_CREDENTIALS", fullPath);
                    _db = FirestoreDb.Create(projectId);
                    _logger.LogInformation("Firestore connected to project: {ProjectId}", projectId);
                }
                else
                {
                    _logger.LogWarning("Service account key missing. Firestore unavailable.");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to connect to Firestore.");
            }
        }

        public FirestoreDb? Db => _db;

        public CollectionReference? GetCollection(string name) =>
            _db?.Collection(name);

        public async Task<string> AddDocumentAsync<T>(string collection, T data) where T : class
        {
            if (_db == null) return string.Empty;
            var col = _db.Collection(collection);
            var doc = await col.AddAsync(data);
            return doc.Id;
        }

        public async Task SetDocumentAsync<T>(string collection, string docId, T data) where T : class
        {
            if (_db == null) return;
            var doc = _db.Collection(collection).Document(docId);
            await doc.SetAsync(data);
        }

        public async Task UpdateDocumentAsync(string collection, string docId, Dictionary<string, object> updates)
        {
            if (_db == null) return;
            var doc = _db.Collection(collection).Document(docId);
            await doc.UpdateAsync(updates);
        }

        public async Task DeleteDocumentAsync(string collection, string docId)
        {
            if (_db == null) return;
            var doc = _db.Collection(collection).Document(docId);
            await doc.DeleteAsync();
        }

        public async Task<T?> GetDocumentAsync<T>(string collection, string docId) where T : class
        {
            if (_db == null) return null;
            var snap = await _db.Collection(collection).Document(docId).GetSnapshotAsync();
            if (!snap.Exists) return null;
            var obj = snap.ConvertTo<T>();
            // Set Id via reflection if property exists
            var idProp = typeof(T).GetProperty("Id");
            idProp?.SetValue(obj, snap.Id);
            return obj;
        }

        public async Task<List<T>> GetCollectionAsync<T>(string collection, string? orderBy = null, bool descending = false) where T : class
        {
            if (_db == null) return new List<T>();
            Query query = _db.Collection(collection);
            if (!string.IsNullOrEmpty(orderBy))
                query = descending ? query.OrderByDescending(orderBy) : query.OrderBy(orderBy);

            var snap = await query.GetSnapshotAsync();
            return snap.Documents.Select(d =>
            {
                var obj = d.ConvertTo<T>();
                typeof(T).GetProperty("Id")?.SetValue(obj, d.Id);
                return obj;
            }).ToList();
        }

        public async Task<T?> GetFirstDocumentAsync<T>(string collection) where T : class
        {
            if (_db == null) return null;
            var snap = await _db.Collection(collection).Limit(1).GetSnapshotAsync();
            if (!snap.Documents.Any()) return null;
            var d = snap.Documents.First();
            var obj = d.ConvertTo<T>();
            typeof(T).GetProperty("Id")?.SetValue(obj, d.Id);
            return obj;
        }
    }
}
