using aux9_compass.DAL.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;

namespace aux9_compass.API.Base
{
    public abstract class BaseController : ControllerBase
    {
        protected readonly IUnitOfWork UnitOfWork;
        protected readonly IMemoryCache? Cache;

        protected BaseController(IUnitOfWork unitOfWork, IMemoryCache? cache = null)
        {
            UnitOfWork = unitOfWork;
            Cache = cache;
        }
    }
}
