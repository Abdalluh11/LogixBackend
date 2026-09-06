using Logix.Application.DTOs.HR;
using Logix.Application.Wrapper;
using Logix.Domain.HR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logix.Application.Interfaces.IServices.HR
{
    public  interface IHrHolidayService :IGenericQueryService<HrHolidayDto,HrHolidayVw>,IGenericWriteService<HrHolidayDto, HrHolidayEditDto>
    {
        Task<IResult<IEnumerable<HrHolidayVw>>> GetEditID(long Id, CancellationToken cancellationToken = default);

    }
}
