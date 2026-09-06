using Logix.API.Helpers;
using Logix.Application.Common;
using Logix.Application.Interfaces.IServices;
namespace Logix.API.Controllers.Main
{
    public class CrmEmailTemplateAttachController : BaseMainApiController
    {
        private readonly IMainServiceManager mainServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ISessionHelper session;
        private readonly ILocalizationService localization;
        private readonly IFilesHelper filesHelper;

        public CrmEmailTemplateAttachController(IMainServiceManager mainServiceManager,
            IPermissionHelper permission,
            ILocalizationService localization,
            ISessionHelper session,
            IFilesHelper filesHelper)
        {
            this.mainServiceManager = mainServiceManager;
            this.permission = permission;
            this.session = session;
            this.localization = localization;
            this.filesHelper = filesHelper;
        }

    }
}
