using Logix.Application.DTOs.SchoolSchedule;
using Logix.Domain.SchoolSchedule;

namespace Logix.Application.Interfaces.IServices.SchoolSchedule
{
    public interface ITTeacherAssignmentService : IGenericQueryService<TTeacherAssignmentDto, TTeacherAssignmentVw>, IGenericWriteService<TTeacherAssignmentDto, TTeacherAssignmentEditDto>
    {
    }
}
