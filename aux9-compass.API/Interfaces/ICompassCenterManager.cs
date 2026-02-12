using aux9_compass.Domain.Objects.Model.CompassCenter;

namespace aux9_compass.API.Interfaces
{
    public interface ICompassCenterManager
    {
        Task<IEnumerable<CompassItemDto>> GetItemsAsync(string filter, CancellationToken ct = default);
        Task<CompassItemDto?> GetItemAsync(int id, CancellationToken ct = default);
        Task<int> CreateItemAsync(CompassItemCreate request, CancellationToken ct = default);
    }
}
