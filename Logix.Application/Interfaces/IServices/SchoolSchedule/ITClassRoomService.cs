using Logix.Application.DTOs.SchoolSchedule;
using Logix.Domain.SchoolSchedule;

namespace Logix.Application.Interfaces.IServices.SchoolSchedule
{
    public interface ITClassRoomService : IGenericQueryService<TClassRoomDto, TClassScheduleVw>, IGenericWriteService<TClassRoomDto, TClassRoomEditDto>
    {
    }
}
