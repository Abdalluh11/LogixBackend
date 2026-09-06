using Logix.Application.DTOs.SchoolSchedule;
using Logix.Domain.SchoolSchedule;

namespace Logix.Application.Interfaces.IServices.SchoolSchedule
{
    public interface ITGradeService : IGenericQueryService<TGradesDto, TGradeVw>, IGenericWriteService<TGradesDto, TGradeEditDto>
    {
    }

}
