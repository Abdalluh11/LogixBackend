using AutoMapper;
using Logix.Application.DTOs.ACC;
using Logix.Domain.ACC;

namespace Logix.Infrastructure.Mapping.ACC
{
    public class AccReconciliationProfile : Profile
    {
        public AccReconciliationProfile()
        {
            CreateMap<AccReconciliationDto, AccReconciliation>().ReverseMap();
            CreateMap<AccReconciliationEditDto, AccReconciliation>().ReverseMap();

        }
    }
}