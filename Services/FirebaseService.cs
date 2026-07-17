using FirebaseAdmin;
using FirebaseAdmin.Auth;
using Google.Apis.Auth.OAuth2;
using Newtonsoft.Json;

namespace SamTracks.Services
{
    public class FirebaseService
    {
        private readonly IConfiguration _config;
        private readonly ILogger<FirebaseService> _logger;
        private readonly string _apiKey;

        public FirebaseService(IConfiguration config, ILogger<FirebaseService> logger)
        {
            _config = config;
            _logger = logger;
            _apiKey = _config["Firebase:ApiKey"] ?? string.Empty;

            InitializeFirebase();
        }

        private void InitializeFirebase()
        {
            if (FirebaseApp.DefaultInstance != null) return;

            try
            {
                var keyPath = _config["Firebase:ServiceAccountKeyPath"] ?? "firebase/serviceAccountKey.json";
                var fullPath = Path.Combine(Directory.GetCurrentDirectory(), keyPath);

                if (!File.Exists(fullPath))
                {
                    _logger.LogWarning("Firebase service account key not found at: {Path}. Please follow firebase/SETUP.md", fullPath);
                    return;
                }

                FirebaseApp.Create(new AppOptions
                {
                    Credential = GoogleCredential.FromFile(fullPath),
                    ProjectId = _config["Firebase:ProjectId"]
                });

                _logger.LogInformation("Firebase initialized successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to initialize Firebase.");
            }
        }

        /// <summary>
        /// Verify a Firebase ID token and return the UID, or null if invalid.
        /// </summary>
        public async Task<string?> VerifyIdTokenAsync(string idToken)
        {
            try
            {
                var decoded = await FirebaseAuth.DefaultInstance.VerifyIdTokenAsync(idToken);
                return decoded.Uid;
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// Sign in with email/password via Firebase REST API.
        /// Returns the ID token on success, null on failure.
        /// </summary>
        public async Task<(string? IdToken, string? Error)> SignInWithEmailPasswordAsync(string email, string password)
        {
            try
            {
                var url = $"https://identitytoolkit.googleapis.com/v1/accounts:signInWithPassword?key={_apiKey}";
                using var client = new HttpClient();

                var payload = new { email, password, returnSecureToken = true };
                var json = JsonConvert.SerializeObject(payload);
                var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

                var response = await client.PostAsync(url, content);
                var responseBody = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    dynamic? err = JsonConvert.DeserializeObject(responseBody);
                    string errorMsg = err?.error?.message ?? "Authentication failed.";
                    return (null, errorMsg);
                }

                dynamic? result = JsonConvert.DeserializeObject(responseBody);
                string idToken = result?.idToken ?? string.Empty;
                return (idToken, null);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Sign-in error.");
                return (null, "An error occurred during sign-in.");
            }
        }
    }
}
