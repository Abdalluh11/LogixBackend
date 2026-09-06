using Logix.Application.Common;
using Logix.Application.Interfaces.IRepositories.Hotel;

namespace Logix.Application.Interfaces.IRepositories
{
    public interface IHotel_RepositoryManager
    {
        IHotWelcomeKitItemRepository HotWelcomeKitItemRepository { get; }
        IHotWelcomeKitRepository HotWelcomeKitRepository { get; }
        IHotWaitlistRepositroy HotWaitlistRepositroy { get; }
        IHotVisitReasonRepsoitroy HotVisitReasonRepsoitroy { get; }
        IUnitOfWork UnitOfWork { get; }


    }
}
