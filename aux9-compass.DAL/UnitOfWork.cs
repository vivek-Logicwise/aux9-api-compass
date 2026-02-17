using aux9_compass.DAL.Interfaces;
using aux9_compass.DAL.Respositories;

namespace aux9_compass.DAL
{
    public sealed class UnitOfWork : IUnitOfWork, IDisposable
    {
        private readonly CompassDbContext context;
        private IAuthorizationRepository? authorizationRepository;
        private IPayerMasterListRepository? payerMasterListRepository;

        public UnitOfWork(CompassDbContext context)
        {
            this.context = context;
        }

        public IAuthorizationRepository AuthorizationRepository =>
            authorizationRepository ??= new AuthorizationRepository(context);

        public IPayerMasterListRepository PayerMasterListRepository =>
            payerMasterListRepository ??= new PayerMasterListRepository(context);

        public Task SaveChangesAsync(CancellationToken ct = default) => context.SaveChangesAsync(ct);

        public void Dispose() => context.Dispose();
    }
}
