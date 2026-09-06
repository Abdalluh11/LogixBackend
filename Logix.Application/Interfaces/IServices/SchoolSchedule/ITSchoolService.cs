using Logix.Application.DTOs.SchoolSchedule;

namespace Logix.Application.Interfaces.IServices.SchoolSchedule
{
    public interface ITSchoolService : IGenericQueryService<TSchoolsDto>, IGenericWriteService<TSchoolsDto, TSchoolsEditDto>
    {
    }
}
