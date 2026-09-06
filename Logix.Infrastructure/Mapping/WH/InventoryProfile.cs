using AutoMapper;
using Logix.Application.DTOs.ACC;
using Logix.Application.DTOs.WH;
using Logix.Domain.ACC;
using Logix.Domain.WH;

namespace Logix.Infrastructure.Mapping.WH
{
    public class InventoryProfile : Profile
    {
        public InventoryProfile()
        {
            CreateMap<WhInventory, WhInventoryDto>().ReverseMap();
            CreateMap<WhInventory, WhInventoryEditDto>().ReverseMap();
            CreateMap<WhInventoryEditDto, WhInventory>().ReverseMap();
            CreateMap<WhInventoryEditDto, WhInventoryDto>().ReverseMap();
        }
    }
}
