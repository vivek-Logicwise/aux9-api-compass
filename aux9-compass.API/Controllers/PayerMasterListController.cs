using aux9_compass.API.Attributes;
using aux9_compass.API.Base;
using aux9_compass.API.Interfaces;
using aux9_compass.DAL.Interfaces;
using aux9_compass.DAL.Models;
using aux9_compass.Domain.Objects.Model.PayerMasterList;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;

namespace aux9_compass.API.Controllers
{
    [ApiController]
    [Route("api/payermasterlist")]
    public sealed class PayerMasterListController : BaseController
    {
        private readonly IPayerMasterListManager manager;

        public PayerMasterListController(
            IPayerMasterListManager manager,
            IUnitOfWork unitOfWork,
            IMemoryCache cache) : base(unitOfWork, cache)
        {
            this.manager = manager;
        }

        [HttpGet("all")]
        [RequestLogging]
        public async Task<ActionResult<IEnumerable<TblPayerMasterList>>> ALL(CancellationToken ct)
        {
            var result = await manager.GetAllAsync(ct);
            return Ok(result);
        }

        [HttpGet("{id:int}")]
        [RequestLogging]
        public async Task<ActionResult<TblPayerMasterList>> GetById(int id, CancellationToken ct)
        {
            var result = await manager.GetByIdAsync(id, ct);
            return result == null ? NotFound() : Ok(result);
        }

        [HttpPost("save")]
        [RequestLogging]
        public async Task<ActionResult<TblPayerMasterList>> Save([FromBody] TblPayerMasterList model, CancellationToken ct)
        {
            var result = await manager.SaveAsync(model, ct);
            return result == null ? NotFound() : Ok(result);
        }

        [HttpPost("delete")]
        [RequestLogging]
        public async Task<ObjectResult> Delete([FromBody] PayerMasterListDelete payload, CancellationToken ct)
        {
            try
            {
                var result = await manager.DeleteAsync(payload.Id, ct);
                return Ok(result);
            }
            catch (Exception ex)
            {
                var response = new ObjectResult(ex);
                response.StatusCode = 500;
                return response;
            }
        }
    }
}

