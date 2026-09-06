using Logix.Application.DTOs.HR;
using Logix.Domain.HR;

namespace Logix.Application.Interfaces.IServices.HR
{
    public interface IHrEmpWorkTimeService : IGenericQueryService<HrEmpWorkTimeDto, HrEmpWorkTime> , IGenericWriteService<HrEmpWorkTimeDto,HrEmpWorkTimeEditDto>
    {

    }
}
