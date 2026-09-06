using Logix.Application.Interfaces.IServices.HR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logix.Application.Interfaces.IServices
{
    public interface IHrServiceManager
    {
        IHrHolidayService HrHolidayService { get; }

        IHrEmpWorkTimeService HrEmpWorkTimeService { get; }
    }
}
