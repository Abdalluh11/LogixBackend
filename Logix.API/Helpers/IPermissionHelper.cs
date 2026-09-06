using Logix.API.Helpers.PermissionStrategies;
using Logix.Application.Extensions;
using Logix.Application.DTOs.Main;
using Logix.Application.Interfaces.IServices;
using Logix.Domain.Main;
using Logix.Application.Wrapper;

namespace Logix.API.Helpers
{
    public interface IPermissionHelper
    {
        Task<bool> HasPermission(long screenId, PermissionType permissionType);
        Task<IResult<SysScreenPermissionDto>> ScreenAllTPermission(long screenId);
    }
    public class PermissionHelper : IPermissionHelper
    {
        private readonly ISession _session;
        private readonly IMainServiceManager serviceManager;

        // By Abdullah Anwar
        private readonly Dictionary<PermissionType, IPermissionStrategy> _strategies;
        //////////////////

        public PermissionHelper(IMainServiceManager serviceManager, IHttpContextAccessor httpContextAccessor, IEnumerable<IPermissionStrategy> strategies)
        {
            _session = httpContextAccessor.HttpContext.Session;
            this.serviceManager = serviceManager;
            // By Abdullah Anwar
            _strategies = strategies.ToDictionary(
                x => x.PermissionType, x => x);
            /////////////////////
        }

        public async Task<bool> HasPermission(long screenId, PermissionType permissionType)
        {
            try
            {
                var user = _session.GetData<SysUser>("user");
                if (user == null)
                {
                    return false;
                }

                if (string.IsNullOrEmpty(user.GroupsId))
                {
                    return false;
                }
                int groupId;
                var hasGroup = int.TryParse(user.GroupsId, out groupId);
                if (!hasGroup || groupId == 0)
                {
                    return false;
                }

                var getPerm = await serviceManager.SysScreenPermissionService.GetByScreenAndGroup(screenId, groupId);
                if (!getPerm.Succeeded)
                {
                    return false;
                }

                /*
                // stop this code By Abdullah Anwar
                switch (permissionType)
                {
                    case PermissionType.Add:
                        return getPerm.Data.ScreenAdd??false;break;
                    case PermissionType.Edit: return getPerm.Data.ScreenEdit??false;break;
                    case PermissionType.Delete: return getPerm.Data.ScreenDelete??false;break;
                    case PermissionType.Show: return getPerm.Data.ScreenShow??false;break;
                    case PermissionType.Print: return getPerm.Data.ScreenPrint??false;break;
                }
                */

                // By Abdullah Anwar
                if (!_strategies.TryGetValue(permissionType, out var strategy))
                    return false;

                return strategy.Check(getPerm.Data);
                /////////////////////

                // stop this code by abdullah Anwar
                //return false;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public async Task<IResult<SysScreenPermissionDto>> ScreenAllTPermission(long screenId)
        {
            try
            {
                var user = _session.GetData<SysUser>("user");
                if (user == null)
                {
                    return Result<SysScreenPermissionDto>.Fail($"--- there is no Data with this screen {screenId}");
                }

                if (string.IsNullOrEmpty(user.GroupsId))
                {
                    return Result<SysScreenPermissionDto>.Fail($"--- there is no Data with this screen {screenId}");
                }
                int groupId;
                var hasGroup = int.TryParse(user.GroupsId, out groupId);
                if (!hasGroup || groupId == 0)
                {
                    return Result<SysScreenPermissionDto>.Fail($"--- there is no Data with this screen {screenId} and group: {groupId}---");
                }

                var getPerm = await serviceManager.SysScreenPermissionService.GetByScreenAndGroup(screenId, groupId);
                if (!getPerm.Succeeded)
                {
                    return Result<SysScreenPermissionDto>.Fail($"--- there is no Data with this screen {screenId} and group: {groupId}---");
                }

                return getPerm;

            }
            catch (Exception ex)
            {
                return Result<SysScreenPermissionDto>.Fail($"--- there is no Data with this screen {screenId}, exeption");
            }
        }



    }


}



