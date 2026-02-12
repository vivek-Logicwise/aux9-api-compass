using aux9_compass.API.Attributes;
using aux9_compass.API.Auth;
using aux9_compass.API.Base;
using aux9_compass.API.Interfaces;
using aux9_compass.DAL.Interfaces;
using aux9_compass.Domain.Objects.Model.CompassCenter;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;

namespace aux9_compass.API.Controllers
{
    // [Authorize]  // TODO: Uncomment when Firebase is configured
    [ApiController]
    [Route("api/compasscenter")]
    public sealed class CompassCenterController : BaseController
    {
        private readonly ICompassCenterManager manager;

        public CompassCenterController(
            ICompassCenterManager manager,
            IUnitOfWork unitOfWork,
            IMemoryCache cache) : base(unitOfWork, cache)
        {
            this.manager = manager;
        }

        [HttpGet("items/{filter}")]
        // [ActiveAuth("compass")]  // TODO: Uncomment when database is configured
        [RequestLogging]
        public async Task<ActionResult<IEnumerable<CompassItemDto>>> GetItems(string filter, CancellationToken ct)
        {
            var result = await manager.GetItemsAsync(filter, ct);
            return Ok(result);
        }

        [HttpGet("item/{id:int}")]
        // [ActiveAuth("compass")]  // TODO: Uncomment when database is configured
        public async Task<ActionResult<CompassItemDto>> GetItem(int id, CancellationToken ct)
        {
            var result = await manager.GetItemAsync(id, ct);
            return result == null ? NotFound() : Ok(result);
        }

        [HttpPost("item")]
        // [ActiveAuth("compass")]  // TODO: Uncomment when database is configured
        public async Task<ActionResult<int>> CreateItem([FromBody] CompassItemCreate request, CancellationToken ct)
        {
            var id = await manager.CreateItemAsync(request, ct);
            return Ok(id);
        }
    }
}
