namespace aux9_compass.DAL.Interfaces
{
    public interface IAuthorizationRepository
    {
        Task<bool> IsUserAuthorizedAsync(string email, string app, CancellationToken ct = default);
    }
}
