using AutoMapper;
using Logix.Application.DTOs.SchoolSchedule;
using Logix.Domain.SchoolSchedule;

namespace Logix.Infrastructure.Mapping.SchoolSchedule
{
    public class TTimeSlotProfile : Profile
    {
        public TTimeSlotProfile()
        {
            CreateMap<TTimeSlot, TTimeSlotDto>().ReverseMap();
            CreateMap<TTimeSlot, TTimeSlotEditDto>().ReverseMap();
        }
    }
}
