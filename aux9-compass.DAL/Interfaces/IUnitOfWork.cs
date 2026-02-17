namespace aux9_compass.DAL.Interfaces
{
    public interface IUnitOfWork
    {
        IAuthorizationRepository AuthorizationRepository { get; }
        IPayerMasterListRepository PayerMasterListRepository { get; }
        Task SaveChangesAsync(CancellationToken ct = default);
    }
}
