using Logix.Application.Common;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IRepositories.HR;

namespace Logix.Infrastructure.Repositories
{
    public class HrRepositoryManager : IHRepositoryManager
    {
        private readonly IHrHolidayRepository hrHolidayRepository;

        private readonly IUnitOfWork unitOfWork;

        private readonly IHrEmpWorkTimeRepository _hrEmpWorkTimeRepository;

        public HrRepositoryManager(IHrHolidayRepository hrHolidayRepository, IHrEmpWorkTimeRepository hrEmpWorkTimeRepository, IUnitOfWork unitOfWork)
        {
            this.hrHolidayRepository = hrHolidayRepository;
            this._hrEmpWorkTimeRepository = hrEmpWorkTimeRepository;
            this.unitOfWork = unitOfWork;
        }
        public IHrHolidayRepository HrHolidayRepository => hrHolidayRepository;
        public IUnitOfWork UnitOfWork => unitOfWork;

        public IHrEmpWorkTimeRepository HrEmpWorkTimeRepository => _hrEmpWorkTimeRepository;
    }
}
