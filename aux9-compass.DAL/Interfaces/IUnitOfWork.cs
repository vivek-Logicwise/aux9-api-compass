namespace aux9_compass.DAL.Interfaces
{
    public interface IUnitOfWork
    {
        ICompassCenterRepository CompassCenterRepository { get; }
        IAuthorizationRepository AuthorizationRepository { get; }
        Task SaveChangesAsync(CancellationToken ct = default);
    }
}
