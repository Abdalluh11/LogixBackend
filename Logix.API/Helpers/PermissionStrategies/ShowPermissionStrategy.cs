using Logix.Application.DTOs.Main;

namespace Logix.API.Helpers.PermissionStrategies
{
    public class ShowPermissionStrategy : IPermissionStrategy
    {
        public PermissionType PermissionType => PermissionType.Show;

        public bool Check(SysScreenPermissionDto permission)
        {
            return permission.ScreenShow ?? false;
        }
    }
}
