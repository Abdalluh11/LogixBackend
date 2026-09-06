using Logix.Application.DTOs.Main;

namespace Logix.API.Helpers.PermissionStrategies
{
    public class PrintPermissionStrategy : IPermissionStrategy
    {
        public PermissionType PermissionType => PermissionType.Print;

        public bool Check(SysScreenPermissionDto permission)
        {
            return permission.ScreenPrint ?? false;
        }
    }
}
