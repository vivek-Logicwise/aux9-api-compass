using AutoMapper;
using aux9_compass.API.Interfaces;
using aux9_compass.DAL.Interfaces;
using aux9_compass.DAL.Models;
using aux9_compass.Domain.Objects.Model.CompassCenter;
using Ganss.Xss;

namespace aux9_compass.API.BAL
{
    public sealed class CompassCenterManager : BaseManager, ICompassCenterManager
    {
        public CompassCenterManager(IUnitOfWork unitOfWork, IMapper mapper, IHtmlSanitizer sanitizer)
            : base(unitOfWork, mapper, sanitizer)
        {
        }

        public async Task<IEnumerable<CompassItemDto>> GetItemsAsync(string filter, CancellationToken ct = default)
        {
            var data = await unitOfWork.CompassCenterRepository.GetItemsAsync(filter, ct);
            return mapper.Map<List<CompassItemDto>>(data);
        }

        public async Task<CompassItemDto?> GetItemAsync(int id, CancellationToken ct = default)
        {
            var entity = await unitOfWork.CompassCenterRepository.GetItemAsync(id, ct);
            return entity == null ? null : mapper.Map<CompassItemDto>(entity);
        }

        public async Task<int> CreateItemAsync(CompassItemCreate request, CancellationToken ct = default)
        {
            var safeName = sanitizer.Sanitize(request.Name).Trim();
            var safeCategory = sanitizer.Sanitize(request.Category).Trim();

            var entity = new CompassItem
            {
                Name = safeName,
                Category = safeCategory,
                IsActive = true
            };

            return await unitOfWork.CompassCenterRepository.CreateItemAsync(entity, ct);
        }
    }
}
