using AutoMapper;
using aux9_compass.API.Interfaces;
using aux9_compass.DAL.Interfaces;
using aux9_compass.DAL.Models;
using Ganss.Xss;

namespace aux9_compass.API.BAL
{
    public sealed class PayerMasterListManager : BaseManager, IPayerMasterListManager
    {
        public PayerMasterListManager(IUnitOfWork unitOfWork, IMapper mapper, IHtmlSanitizer sanitizer)
            : base(unitOfWork, mapper, sanitizer)
        {
        }

        public async Task<IEnumerable<TblPayerMasterList>> GetAllAsync(CancellationToken ct = default)
        {
            return await unitOfWork.PayerMasterListRepository.GetAllAsync(ct);
        }

        public async Task<TblPayerMasterList?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await unitOfWork.PayerMasterListRepository.GetByIdAsync(id, ct);
        }

        public async Task<TblPayerMasterList?> SaveAsync(TblPayerMasterList model, CancellationToken ct = default)
        {
            return await unitOfWork.PayerMasterListRepository.SaveAsync(model, ct);
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        {
            return await unitOfWork.PayerMasterListRepository.DeleteAsync(id, ct);
        }
    }
}

