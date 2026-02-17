using aux9_compass.DAL.Interfaces;
using aux9_compass.DAL.Models;
using aux9_compass.DAL.Respositories;

namespace aux9_compass.DAL
{
    public sealed class UnitOfWork : IUnitOfWork, IDisposable
    {
        private readonly CompassDbContext context;
        private readonly ArxCompassContext arxContext;
        private ICompassCenterRepository? compassCenterRepository;
        private IAuthorizationRepository? authorizationRepository;
        private IPayerMasterListRepository? payerMasterListRepository;

        public UnitOfWork(CompassDbContext context, ArxCompassContext arxContext)
        {
            this.context = context;
            this.arxContext = arxContext;
        }

        public ICompassCenterRepository CompassCenterRepository =>
            compassCenterRepository ??= new CompassCenterRepository(context);

        public IAuthorizationRepository AuthorizationRepository =>
            authorizationRepository ??= new AuthorizationRepository(context);

        public IPayerMasterListRepository PayerMasterListRepository =>
            payerMasterListRepository ??= new PayerMasterListRepository(arxContext);

        public Task SaveChangesAsync(CancellationToken ct = default) => context.SaveChangesAsync(ct);

        public void Dispose()
        {
            context.Dispose();
            arxContext.Dispose();
        }
    }
}
