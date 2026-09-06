using Logix.Application.DTOs.Main;

namespace Logix.API.Helpers.PermissionStrategies
{
    public class DeletePermissionStrategy : IPermissionStrategy
    {
        public PermissionType PermissionType => PermissionType.Delete;

        public bool Check(SysScreenPermissionDto permission)
        {
            return permission.ScreenDelete ?? false;
        }
    }
}
