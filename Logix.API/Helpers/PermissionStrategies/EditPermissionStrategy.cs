using Logix.Application.DTOs.Main;

namespace Logix.API.Helpers.PermissionStrategies
{
    public class EditPermissionStrategy : IPermissionStrategy
    {
        public PermissionType PermissionType => PermissionType.Edit;

        public bool Check(SysScreenPermissionDto permission)
        {
            return permission.ScreenEdit ?? false;
        }
    }
}
