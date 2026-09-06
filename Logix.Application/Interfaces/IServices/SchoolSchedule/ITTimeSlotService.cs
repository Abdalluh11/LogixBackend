using Logix.Application.DTOs.SchoolSchedule;

namespace Logix.Application.Interfaces.IServices.SchoolSchedule
{
    public interface ITTimeSlotService : IGenericQueryService<TTimeSlotDto>, IGenericWriteService<TTimeSlotDto, TTimeSlotEditDto>
    {
    }
}
