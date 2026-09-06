using Logix.API.Helpers;
using Logix.Application.Common;

namespace Logix.API.Controllers.Main
{
    public class EmailTemplateController : BaseMainApiController
    {
        private readonly IPermissionHelper permission;
        private readonly ISessionHelper session;
        private readonly ILocalizationService localization;

        public EmailTemplateController(
            IPermissionHelper permission,
            ILocalizationService localization,
            ISessionHelper session)
        {
            this.permission = permission;
            this.session = session;
            this.localization = localization;
        }






    }
}