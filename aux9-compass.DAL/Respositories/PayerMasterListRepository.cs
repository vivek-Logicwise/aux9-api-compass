using aux9_compass.DAL.Interfaces;
using aux9_compass.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace aux9_compass.DAL.Respositories
{
    public sealed class PayerMasterListRepository : IPayerMasterListRepository
    {
        private readonly ArxCompassContext context;

        public PayerMasterListRepository(ArxCompassContext context)
        {
            this.context = context;
        }

        public async Task<IEnumerable<TblPayerMasterList>> GetAllAsync(CancellationToken ct = default)
        {
            return await context.TblPayerMasterLists.AsNoTracking().ToListAsync(ct);
        }

        public async Task<TblPayerMasterList?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await context.TblPayerMasterLists.AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id, ct);
        }

        public async Task<TblPayerMasterList?> SaveAsync(TblPayerMasterList model, CancellationToken ct = default)
        {
            // Update-only: do not create new records
            var entity = await context.TblPayerMasterLists
                .FirstOrDefaultAsync(x => x.Id == model.Id, ct);

            if (entity == null)
                return null;

            context.Entry(entity).CurrentValues.SetValues(model);
            entity.Id = model.Id; // ensure PK is unchanged

            await context.SaveChangesAsync(ct);
            return entity;
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        {
            var entity = await context.TblPayerMasterLists.FirstOrDefaultAsync(x => x.Id == id, ct);
            if (entity == null)
                return false;
            context.TblPayerMasterLists.Remove(entity);
            await context.SaveChangesAsync(ct);
            return true;
        }
    }
}

