using AutoMapper;
using Logix.Application.DTOs.SchoolSchedule;
using Logix.Domain.SchoolSchedule;

namespace Logix.Infrastructure.Mapping.SchoolSchedule
{
    public class TGradeProfile : Profile
    {
        public TGradeProfile()
        {
            CreateMap<TGrade, TGradesDto>().ReverseMap();
            CreateMap<TGrade, TGradeEditDto>().ReverseMap();
        }
    }
}
