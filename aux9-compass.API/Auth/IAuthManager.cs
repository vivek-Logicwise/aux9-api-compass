using aux9_compass.Domain.Objects.Model.Auth;
using FirebaseAdmin.Auth;

namespace aux9_compass.API.Auth
{
    public interface IAuthManager
    {
        Task<string> GetResetLinkUrl(FirebaseResetPassword request);
        Task<IEnumerable<FirebaseUser>> GetFirebaseUsersList();
        Task<UserRecord> AddFirebaseUser(FirebaseUserSave user);
        Task<string> DeleteFirebaseUser(string uid);
        Task<string> ResetPassword(string uid);
    }
}
