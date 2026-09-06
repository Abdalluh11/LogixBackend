using Logix.Application.Common;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IRepositories.Hotel;

namespace Logix.Infrastructure.Repositories
{
    public class Hotel_RepsoitoryManager : IHotel_RepositoryManager
    {
        private IHotWelcomeKitItemRepository hotWelcomeKitItemRepository;
        private IHotWelcomeKitRepository hotWelcomeKitRepository;
        private readonly IHotWaitlistRepositroy hotWaitlistRepositroy;
        private readonly IHotVisitReasonRepsoitroy hotVisitReasonRepsoitroy;
        private IUnitOfWork unitOfWork;

        public Hotel_RepsoitoryManager(IHotWelcomeKitItemRepository hotWelcomeKitItemRepository, IHotWelcomeKitRepository hotWelcomeKitRepository, IHotWaitlistRepositroy hotWaitlistRepositroy, IHotVisitReasonRepsoitroy hotVisitReasonRepsoitroy, IUnitOfWork unitOfWork)
        {
            this.hotWelcomeKitItemRepository = hotWelcomeKitItemRepository;
            this.hotWelcomeKitRepository = hotWelcomeKitRepository;
            this.hotWaitlistRepositroy = hotWaitlistRepositroy;
            this.hotVisitReasonRepsoitroy = hotVisitReasonRepsoitroy;
            this.unitOfWork = unitOfWork;
        }

        public IHotWelcomeKitItemRepository HotWelcomeKitItemRepository => hotWelcomeKitItemRepository;

        public IHotWelcomeKitRepository HotWelcomeKitRepository => hotWelcomeKitRepository;

        public IUnitOfWork UnitOfWork => unitOfWork;

        public IHotWaitlistRepositroy HotWaitlistRepositroy => hotWaitlistRepositroy;

        public IHotVisitReasonRepsoitroy HotVisitReasonRepsoitroy => hotVisitReasonRepsoitroy;
    }
}
