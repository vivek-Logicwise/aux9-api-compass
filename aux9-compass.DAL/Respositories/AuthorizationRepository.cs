using aux9_compass.DAL.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace aux9_compass.DAL.Respositories
{
    public sealed class AuthorizationRepository : BaseRepository, IAuthorizationRepository
    {
        public AuthorizationRepository(CompassDbContext context) : base(context)
        {
        }

        public async Task<bool> IsUserAuthorizedAsync(string email, string app, CancellationToken ct = default)
        {
            return await context.Set<aux9_compass.DAL.Models.AuthorizationEntry>()
                .AsNoTracking()
                .AnyAsync(x => x.Email == email && x.App == app && x.IsActive, ct);
        }
    }
}
