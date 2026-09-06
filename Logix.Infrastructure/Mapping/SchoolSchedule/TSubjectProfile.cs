using AutoMapper;
using Logix.Application.DTOs.SchoolSchedule;
using Logix.Domain.SchoolSchedule;

namespace Logix.Infrastructure.Mapping.SchoolSchedule
{
    public class TSubjectProfile : Profile
    {
        public TSubjectProfile()
        {
            CreateMap<TSubject, TSubjectDto>().ReverseMap();
            CreateMap<TSubject, TSubjectEditDto>().ReverseMap();
        }
    }
}
