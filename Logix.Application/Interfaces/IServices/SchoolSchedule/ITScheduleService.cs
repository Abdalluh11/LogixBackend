using Logix.Application.DTOs.SchoolSchedule;
using Logix.Application.Wrapper;
using Logix.Domain.SchoolSchedule;

namespace Logix.Application.Interfaces.IServices.SchoolSchedule
{
    public interface ITScheduleService : IGenericQueryService<TScheduleDto, TScheduleFullVw>, IGenericWriteService<TScheduleDto, TScheduleEditDto>
    {
        Task<IResult<IEnumerable<TScheduleFullVw>>> GetAllVW(CancellationToken cancellationToken = default);

    }
}
