using AutoMapper;
using Logix.Application.DTOs.WH;
using Logix.Domain.WH;

namespace Logix.Infrastructure.Mapping.UnitOfMeasureMapping
{
    public class UnitOfMeasureProfile : Profile
    {
        public UnitOfMeasureProfile()
        {
            CreateMap<WhUnit, WhUnitDto>().ReverseMap();
            CreateMap<WhUnit, WhInventorySectionEditDto>().ReverseMap();
        }
    }
}
