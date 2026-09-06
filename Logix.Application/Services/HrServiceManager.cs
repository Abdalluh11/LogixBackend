using Logix.Application.Interfaces.IServices;
using Logix.Application.Interfaces.IServices.HR;

namespace Logix.Application.Services
{
    public class HrServiceManager : IHrServiceManager
    {
        private readonly IHrHolidayService hrHolidayService;
        private readonly IHrEmpWorkTimeService hrWorkTimeService;

        public HrServiceManager(IHrHolidayService serviceManager, IHrEmpWorkTimeService hrWorkTimeService)
        {
            hrHolidayService = serviceManager;
            this.hrWorkTimeService = hrWorkTimeService;
        }

        public IHrHolidayService HrHolidayService => hrHolidayService;

        public IHrEmpWorkTimeService HrEmpWorkTimeService => hrWorkTimeService;
    }
}
