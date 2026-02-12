using aux9_compass.DAL.Interfaces;
using aux9_compass.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace aux9_compass.DAL.Respositories
{
    public sealed class CompassCenterRepository : BaseRepository, ICompassCenterRepository
    {
        public CompassCenterRepository(CompassDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<CompassItem>> GetItemsAsync(string filter, CancellationToken ct = default)
        {
            var query = context.CompassItems.AsNoTracking();
            if (!string.Equals(filter, "all", StringComparison.OrdinalIgnoreCase))
            {
                query = query.Where(x => x.Category == filter);
            }
            return await query.OrderBy(x => x.Name).ToListAsync(ct);
        }

        public async Task<CompassItem?> GetItemAsync(int id, CancellationToken ct = default)
        {
            return await context.CompassItems.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, ct);
        }

        public async Task<int> CreateItemAsync(CompassItem item, CancellationToken ct = default)
        {
            context.CompassItems.Add(item);
            await context.SaveChangesAsync(ct);
            return item.Id;
        }
    }
}
