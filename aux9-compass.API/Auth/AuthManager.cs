using aux9_compass.Domain.Objects.Model.Auth;
using FirebaseAdmin.Auth;

namespace aux9_compass.API.Auth
{
    public sealed class AuthManager : IAuthManager
    {
        private readonly ILogger<AuthManager> logger;

        public AuthManager(ILogger<AuthManager> logger)
        {
            this.logger = logger;
        }

        public async Task<string> GetResetLinkUrl(FirebaseResetPassword request)
        {
            if (string.IsNullOrWhiteSpace(request.Email))
            {
                throw new ArgumentException("Email is required", nameof(request));
            }

            var link = await FirebaseAuth.DefaultInstance.GeneratePasswordResetLinkAsync(request.Email)
                .ConfigureAwait(false);

            return link;
        }

        public async Task<IEnumerable<FirebaseUser>> GetFirebaseUsersList()
        {
            var results = new List<FirebaseUser>();
            var asyncEnum = FirebaseAuth.DefaultInstance.ListUsersAsync(null);
            await foreach (var user in asyncEnum.ConfigureAwait(false))
            {
                results.Add(new FirebaseUser
                {
                    Uid = user.Uid,
                    Email = user.Email,
                    DisplayName = user.DisplayName
                });
            }

            return results;
        }

        public async Task<UserRecord> AddFirebaseUser(FirebaseUserSave user)
        {
            var args = new UserRecordArgs
            {
                Email = user.Email,
                Password = user.Password,
                DisplayName = user.DisplayName
            };

            return await FirebaseAuth.DefaultInstance.CreateUserAsync(args).ConfigureAwait(false);
        }

        public async Task<string> DeleteFirebaseUser(string uid)
        {
            await FirebaseAuth.DefaultInstance.DeleteUserAsync(uid).ConfigureAwait(false);
            return "OK";
        }

        public async Task<string> ResetPassword(string uid)
        {
            var user = await FirebaseAuth.DefaultInstance.GetUserAsync(uid).ConfigureAwait(false);
            if (string.IsNullOrWhiteSpace(user.Email))
            {
                throw new InvalidOperationException("User has no email.");
            }

            return await FirebaseAuth.DefaultInstance.GeneratePasswordResetLinkAsync(user.Email)
                .ConfigureAwait(false);
        }
    }
}
