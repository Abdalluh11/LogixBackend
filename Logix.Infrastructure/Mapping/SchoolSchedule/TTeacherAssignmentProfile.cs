using AutoMapper;
using Logix.Application.DTOs.SchoolSchedule;
using Logix.Domain.SchoolSchedule;

namespace Logix.Infrastructure.Mapping.SchoolSchedule
{
    public class TTeacherAssignmentProfile : Profile
    {
        public TTeacherAssignmentProfile()
        {
            CreateMap<TTeacherAssignment, TTeacherAssignmentDto>().ReverseMap();
            CreateMap<TTeacherAssignment, TTeacherAssignmentEditDto>().ReverseMap();
        }
    }
}
