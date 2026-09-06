using Logix.Application.DTOs.Main;

namespace Logix.API.Helpers.PermissionStrategies
{
    public interface IPermissionStrategy
    {
        PermissionType PermissionType { get; }
        bool Check(SysScreenPermissionDto permission);
    }
}
