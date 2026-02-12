using aux9_compass.DAL.Interfaces;
using aux9_compass.DAL.Respositories;

namespace aux9_compass.DAL
{
    public sealed class UnitOfWork : IUnitOfWork, IDisposable
    {
        private readonly CompassDbContext context;
        private ICompassCenterRepository? compassCenterRepository;
        private IAuthorizationRepository? authorizationRepository;

        public UnitOfWork(CompassDbContext context)
        {
            this.context = context;
        }

        public ICompassCenterRepository CompassCenterRepository =>
            compassCenterRepository ??= new CompassCenterRepository(context);

        public IAuthorizationRepository AuthorizationRepository =>
            authorizationRepository ??= new AuthorizationRepository(context);

        public Task SaveChangesAsync(CancellationToken ct = default) => context.SaveChangesAsync(ct);

        public void Dispose()
        {
            context.Dispose();
        }
    }
}
