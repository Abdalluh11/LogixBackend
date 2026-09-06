using Logix.Application.Interfaces.IServices;
using Logix.Application.Interfaces.IServices.Hotel;

namespace Logix.Application.Services
{
    public class Hotel_ServiceManager : IHotel_ServiceManager
    {
        private readonly IHotWelcomeKitItemService hotWelcomeKitItemService;
        private readonly IHotWelcomeKitService hotWelcomeKitService;
        private readonly IHotWaitlistService hotWaitlistService;
        private readonly IHotVisitReasonService hotVisitReasonService;

        public Hotel_ServiceManager
            (
            IHotWelcomeKitItemService hotWelcomeKitItemService,
            IHotWelcomeKitService hotWelcomeKitService,
            IHotWaitlistService hotWaitlistService,
            IHotVisitReasonService hotVisitReasonService
            )
        {
            this.hotWelcomeKitItemService = hotWelcomeKitItemService;
            this.hotWelcomeKitService = hotWelcomeKitService;
            this.hotWaitlistService = hotWaitlistService;
            this.hotVisitReasonService = hotVisitReasonService;
        }

        public IHotWelcomeKitService HotWelcomeKitService => hotWelcomeKitService;

        public IHotWelcomeKitItemService HotWelcomeKitItemService => hotWelcomeKitItemService;

        public IHotWaitlistService HotWaitlistService => hotWaitlistService;

        public IHotVisitReasonService HotVisitReasonService => hotVisitReasonService;
    }
}
