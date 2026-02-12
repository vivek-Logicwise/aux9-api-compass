using AutoMapper;
using aux9_compass.DAL.Interfaces;
using Ganss.Xss;

namespace aux9_compass.API.BAL
{
    public abstract class BaseManager
    {
        protected readonly IUnitOfWork unitOfWork;
        protected readonly IMapper mapper;
        protected readonly IHtmlSanitizer sanitizer;

        protected BaseManager(IUnitOfWork unitOfWork, IMapper mapper, IHtmlSanitizer sanitizer)
        {
            this.unitOfWork = unitOfWork;
            this.mapper = mapper;
            this.sanitizer = sanitizer;
        }
    }
}
