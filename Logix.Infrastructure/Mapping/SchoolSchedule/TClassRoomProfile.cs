using AutoMapper;
using Logix.Application.DTOs.SchoolSchedule;
using Logix.Domain.SchoolSchedule;

namespace Logix.Infrastructure.Mapping.SchoolSchedule
{
    internal class TClassRoomProfile : Profile
    {
        public TClassRoomProfile()
        {
            CreateMap<TTeacherAssignment, TClassRoomDto>().ReverseMap();
            CreateMap<TTeacherAssignment, TClassRoomEditDto>().ReverseMap();
        }
    }
}
