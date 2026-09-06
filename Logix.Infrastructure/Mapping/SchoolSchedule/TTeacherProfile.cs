using AutoMapper;
using Logix.Application.DTOs.SchoolSchedule;
using Logix.Domain.SchoolSchedule;

namespace Logix.Infrastructure.Mapping.SchoolSchedule
{
    public class TTeacherProfile : Profile
    {
        public TTeacherProfile()
        {
            CreateMap<TTeacher, TTeacherDto>().ReverseMap();
            CreateMap<TTeacher, TTeacherEditDto>().ReverseMap();
            // CreateMap<TTeacher, TTecherVw>().ReverseMap();
            //CreateMap<TTeacher, TTecherVw>()
            //    .ForMember(d => d.Name,
            //        o => o.MapFrom( s => s.School));

        }
    }
}
