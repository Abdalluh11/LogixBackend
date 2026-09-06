using Logix.Application.Common;
using Logix.Application.Interfaces.IRepositories.HR;

namespace Logix.Application.Interfaces.IRepositories
{
    public interface IHRepositoryManager
    {
        IHrHolidayRepository HrHolidayRepository { get; }

        IHrEmpWorkTimeRepository HrEmpWorkTimeRepository { get; }

        IUnitOfWork UnitOfWork { get; }
    }
}
