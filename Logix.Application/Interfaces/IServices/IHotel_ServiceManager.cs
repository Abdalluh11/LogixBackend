using Logix.Application.Interfaces.IServices.Hotel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logix.Application.Interfaces.IServices
{
    public interface IHotel_ServiceManager
    {
        IHotWelcomeKitItemService HotWelcomeKitItemService { get; }
        IHotWelcomeKitService HotWelcomeKitService { get; }

        IHotWaitlistService  HotWaitlistService { get; }
        IHotVisitReasonService HotVisitReasonService { get; }

    }
}
