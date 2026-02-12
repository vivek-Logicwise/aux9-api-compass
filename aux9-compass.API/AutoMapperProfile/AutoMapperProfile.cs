using AutoMapper;
using aux9_compass.DAL.Models;
using aux9_compass.Domain.Objects.Model.CompassCenter;

namespace aux9_compass.API.AutoMapperProfile
{
    public sealed class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<CompassItem, CompassItemDto>();
            CreateMap<CompassItemCreate, CompassItem>();
        }
    }
}
