using Logix.Application.DTOs.SchoolSchedule;

namespace Logix.Application.Interfaces.IServices.SchoolSchedule
{
    public interface ITSubjectService : IGenericQueryService<TSubjectDto>, IGenericWriteService<TSubjectDto, TSubjectEditDto>
    {
    }
}
