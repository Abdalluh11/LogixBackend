using Logix.Application.DTOs.Main;

namespace Logix.API.Helpers.PermissionStrategies
{
    public class AddPermissionStrategy : IPermissionStrategy
    {
        public PermissionType PermissionType => PermissionType.Add;

        public bool Check(SysScreenPermissionDto permission)
        {
            return permission.ScreenAdd ?? false;
        }
    }
}
