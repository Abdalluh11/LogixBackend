using Logix.Application.DTOs.SchoolSchedule;
using Logix.Domain.SchoolSchedule;

namespace Logix.Application.Interfaces.IServices.SchoolSchedule
{
    public interface ITTeacherService : IGenericQueryService<TTeacherDto, TTecherVw>, IGenericWriteService<TTeacherDto, TTeacherEditDto>
    {

    }
}
