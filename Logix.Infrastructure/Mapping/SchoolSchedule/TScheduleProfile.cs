using AutoMapper;
using Logix.Application.DTOs.SchoolSchedule;
using Logix.Domain.SchoolSchedule;

namespace Logix.Infrastructure.Mapping.SchoolSchedule
{
    public class TScheduleProfile : Profile
    {
        public TScheduleProfile()
        {
            CreateMap<TSchedule, TScheduleDto>().ReverseMap();
            CreateMap<TSchedule, TScheduleEditDto>().ReverseMap();
        }
    }
}
