using aux9_compass.DAL.Models;

namespace aux9_compass.DAL.Interfaces
{
    public interface ICompassCenterRepository
    {
        Task<IEnumerable<CompassItem>> GetItemsAsync(string filter, CancellationToken ct = default);
        Task<CompassItem?> GetItemAsync(int id, CancellationToken ct = default);
        Task<int> CreateItemAsync(CompassItem item, CancellationToken ct = default);
    }
}
