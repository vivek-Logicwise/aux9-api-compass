using aux9_compass.DAL.Models;

namespace aux9_compass.API.Interfaces
{
    public interface IPayerMasterListManager
    {
        Task<IEnumerable<TblPayerMasterList>> GetAllAsync(CancellationToken ct = default);
        Task<TblPayerMasterList?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<TblPayerMasterList?> SaveAsync(TblPayerMasterList model, CancellationToken ct = default);
        Task<bool> DeleteAsync(int id, CancellationToken ct = default);
    }
}

