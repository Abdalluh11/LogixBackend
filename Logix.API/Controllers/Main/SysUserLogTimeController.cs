using Logix.API.Helpers;
using Logix.Application.Common;
using Logix.Application.DTOs.Main;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Wrapper;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;

namespace Logix.API.Controllers.Main
{
    public class CurrentUsersFilter
    {
        public int? UserTypeId { get; set; }
        public string? UserFullName { get; set; }
    }

    public class SysUserLogTimeController : BaseMainApiController
    {
        private readonly IMainServiceManager mainServiceManager;
        private readonly IPermissionHelper permission;
        private readonly IDDListHelper listHelper;
        private readonly ISessionHelper session;
        private readonly ILocalizationService localization;

        public SysUserLogTimeController(IMainServiceManager mainServiceManager,
            IPermissionHelper permission,
            IDDListHelper listHelper,
            ILocalizationService localization,
            ISessionHelper session,
            IFilesHelper filesHelper)
        {
            this.mainServiceManager = mainServiceManager;
            this.permission = permission;
            this.listHelper = listHelper;
            this.session = session;
            this.localization = localization;
        }

        //عداد الدخول
        [HttpPost("LoginCounter")]
        public async Task<ActionResult> LoginCounter(SysUserLogTimeSearchVm filter)
        {
            try
            {
                var chk = await permission.HasPermission(101, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                var items = await mainServiceManager.SysUserLogTimeService.GetAllVW(a => (
                    filter.UserTypeId == null || (a.UserTypeId != null && a.UserTypeId == filter.UserTypeId))
                    && (string.IsNullOrEmpty(filter.LoginTime) || (a.LoginTime != null && a.LoginTime >= DateTime.ParseExact(filter.LoginTime, "dd/MM/yyyy", CultureInfo.InvariantCulture)))
                    && (string.IsNullOrEmpty(filter.LogoutTime) || (a.LoginTime != null && a.LoginTime <= DateTime.ParseExact(filter.LogoutTime, "dd/MM/yyyy", CultureInfo.InvariantCulture)))
                    );
                if (items.Succeeded)
                {
                    var res = items.Data.AsQueryable();

                    var x = res.GroupBy(l => l.UserFullname).Select(g => new
                    {
                        USER_FULLNAME = g.Key,
                        Num_of_entries = g.Count()
                    }).ToList();

                    List<SysUserLogTimeVm> results = new List<SysUserLogTimeVm>();
                    foreach (var item in x)
                    {
                        SysUserLogTimeVm result = new SysUserLogTimeVm()
                        {
                            UserFullName = item.USER_FULLNAME,
                            NumOfEntries = item.Num_of_entries
                        };
                        results.Add(result);
                    }
                    return Ok(await Result<List<SysUserLogTimeVm>>.SuccessAsync(results));
                }
                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in LoginCounter SysUserLogTimeController, MESSAGE: {ex.Message}"));
            }
        }

        //المتواجدون حاليا
        [HttpPost("CurrentUsers")]

        public async Task<IActionResult> CurrentUsers(CurrentUsersFilter filter)
        {
            try
            {
                var chk = await permission.HasPermission(92, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                var items = await mainServiceManager.SysUserLogTimeService.GetAllVW(u => u.Offline == false
                 && (filter.UserTypeId == null || (u.UserTypeId != null && u.UserTypeId == filter.UserTypeId)));
                if (items.Succeeded)
                {
                    var res = items.Data.DistinctBy(u => u.UserFullname);

                    var final = res.ToList();
                    List<CurrentUsersFilter> result = new();
                    foreach (var item in final)
                    {
                        result.Add(new CurrentUsersFilter { UserFullName = item.UserFullname });
                    }
                    return Ok(await Result<List<CurrentUsersFilter>>.SuccessAsync(result));
                }

                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in CurrentUsers SysUserLogTimeController, MESSAGE: {ex.Message}"));
            }
        }

        //العمليات التي تمت على النظام
        [HttpPost("GetAllActivityByTransaction")]
        public async Task<ActionResult> GetAllActivityByTransaction(SysActivityLogFilterDto filter)
        {
            try
            {
                var chk = await permission.HasPermission(1100, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                var items = await mainServiceManager.SysActivityLogService.GetAllVW(a => a.ActivityTypeId > 0
                && (string.IsNullOrEmpty(filter.ActivityDateFrom) || (a.ActivityDate != null && a.ActivityDate.Value.Date >= DateTime.ParseExact(filter.ActivityDateFrom, "dd/MM/yyyy", CultureInfo.InvariantCulture)))
                && (string.IsNullOrEmpty(filter.ActivityDateTo) || (a.ActivityDate != null && a.ActivityDate.Value.Date <= DateTime.ParseExact(filter.ActivityDateTo, "dd/MM/yyyy", CultureInfo.InvariantCulture)))
                && (filter.ActivityTypeId == null || (a.ActivityTypeId != null && a.ActivityTypeId == filter.ActivityTypeId))
                && (filter.ScreenId == null || (a.ScreenId != null && a.ScreenId == filter.ScreenId))
                && (filter.TablePrimarykey == null || (a.TablePrimarykey != null && a.TablePrimarykey == filter.TablePrimarykey))
                && (string.IsNullOrEmpty(filter.UserId) || !string.IsNullOrEmpty(a.UserId) && a.UserId.Equals(filter.UserId))
               );
                if (items.Succeeded)
                {
                    var res = items.Data.AsQueryable();

                    var groupRes = res.GroupBy(l => new { l.ScreenName, l.ScreenName2 }).Select(g => new
                    {
                        ScreenName = session.Language == 1 ? g.Key.ScreenName : g.Key.ScreenName2,
                        TranscationCount = g.Count()
                    }).ToList();

                    List<SysActivityLogVM> results = new List<SysActivityLogVM>();
                    foreach (var item in groupRes)
                    {
                        SysActivityLogVM result = new SysActivityLogVM()
                        {
                            ScreenName = item.ScreenName,
                            TranscationCount = item.TranscationCount
                        };
                        results.Add(result);
                    }

                    return Ok(await Result<List<SysActivityLogVM>>.SuccessAsync(results));
                }
                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetAllActivityByTransaction SysUserLogTimeController, MESSAGE: {ex.Message}"));
            }
        }

        //تحركات المستخدمين
        [HttpPost("GetAllActivityLog")]
        public async Task<ActionResult> GetAllActivityLog(SysActivityLogFilterDto filter)
        {
            try
            {
                var chk = await permission.HasPermission(100, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                var items = await mainServiceManager.SysActivityLogService.GetAllVW(a => a.ActivityTypeId > 0
                && (string.IsNullOrEmpty(filter.ActivityDateFrom) || (a.ActivityDate != null && a.ActivityDate.Value.Date >= DateTime.ParseExact(filter.ActivityDateFrom, "dd/MM/yyyy", CultureInfo.InvariantCulture)))
                && (string.IsNullOrEmpty(filter.ActivityDateTo) || (a.ActivityDate != null && a.ActivityDate.Value.Date <= DateTime.ParseExact(filter.ActivityDateTo, "dd/MM/yyyy", CultureInfo.InvariantCulture)))
                && (filter.ActivityTypeId == null || (a.ActivityTypeId != null && a.ActivityTypeId == filter.ActivityTypeId))
                && (filter.ScreenId == null || (a.ScreenId != null && a.ScreenId == filter.ScreenId))
                && (filter.TablePrimarykey == null || (a.TablePrimarykey != null && a.TablePrimarykey == filter.TablePrimarykey))
                && (string.IsNullOrEmpty(filter.UserId) || !string.IsNullOrEmpty(a.UserId) && a.UserId.Equals(filter.UserId))
               );
                if (items.Succeeded)
                {
                    var res = items.Data.ToList();

                    List<SysActivityLogVM> results = new();
                    foreach (var item in res)
                    {
                        SysActivityLogVM result = new SysActivityLogVM()
                        {
                            ScreenName = session.Language == 1 ? item.ScreenName : item.ScreenName2,
                            ActivityType = item.ActivityType,
                            UserFullname = item.UserFullname,
                            ActivityDate = item.ActivityDate != null ? item.ActivityDate.Value.ToString("dd/MM/yyyy h:mm:ss tt") : "",
                            TablePrimarykey = item.TablePrimarykey
                        };
                        results.Add(result);
                    }
                    return Ok(await Result<List<SysActivityLogVM>>.SuccessAsync(results));
                }
                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetAllActivityLog SysUserLogTimeController, MESSAGE: {ex.Message}"));
            }
        }
    }
}
