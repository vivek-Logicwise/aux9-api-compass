using aux9_compass.DAL.Models;

namespace aux9_compass.DAL.Interfaces
{
    public interface IPayerMasterListRepository
    {
        Task<IEnumerable<TblPayerMasterList>> GetAllAsync(CancellationToken ct = default);
        Task<TblPayerMasterList?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<TblPayerMasterList?> SaveAsync(TblPayerMasterList model, CancellationToken ct = default);
        Task<bool> DeleteAsync(int id, CancellationToken ct = default);
    }
}

