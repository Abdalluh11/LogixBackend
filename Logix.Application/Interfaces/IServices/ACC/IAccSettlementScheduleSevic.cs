using Logix.Application.DTOs.ACC;
using Logix.Domain.ACC;

namespace Logix.Application.Interfaces.IServices.ACC
{
    public interface IAccSettlementScheduleSevic :IGenericQueryService<AccSettlementScheduleDto, AccSettlementSchedule>,IGenericWriteService<AccSettlementScheduleDto, AccSettlementScheduleEditDto>
    {

    }
}
