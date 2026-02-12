using FirebaseAdmin;
using Google.Apis.Auth.OAuth2;

namespace aux9_compass.API.Auth
{
    public static class FirebaseConfig
    {
        public static void Init(IConfiguration config)
        {
            if (FirebaseApp.DefaultInstance != null)
            {
                return;
            }

            var credentialPath = config["Authentication:Firebase:ServiceAccountPath"];
            if (string.IsNullOrWhiteSpace(credentialPath) || !File.Exists(credentialPath))
            {
                return;
            }

            try
            {
                FirebaseApp.Create(new AppOptions
                {
                    Credential = GoogleCredential.FromFile(credentialPath)
                });
            }
            catch
            {
                // Skip Firebase initialization if the file cannot be read locally.
            }
        }
    }
}
