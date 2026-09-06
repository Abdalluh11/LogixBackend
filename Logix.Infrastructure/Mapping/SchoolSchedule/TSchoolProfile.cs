using AutoMapper;
using Logix.Application.DTOs.SchoolSchedule;
using Logix.Domain.SchoolSchedule;

namespace Logix.Infrastructure.Mapping.SchoolSchedule
{
    public class TSchoolProfile : Profile
    {
        public TSchoolProfile()
        {
            CreateMap<TSchool, TSchoolsDto>().ReverseMap();
            CreateMap<TSchool, TSchoolsEditDto>().ReverseMap();
        }
    }
}
