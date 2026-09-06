using Logix.API.Helpers;
using Logix.Application.Common;
using Logix.Application.DTOs.Main;
using Logix.Application.Interfaces.IServices;
using Logix.Domain.Main;
using Logix.Application.Wrapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Logix.API.Controllers.Main
{
    public class SysGroupController : BaseMainApiController
    {
        private readonly IMainServiceManager mainServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ISessionHelper session;
        private readonly ILocalizationService localization;
        private readonly IApiDDLHelper ddlHelper;

        public SysGroupController(IMainServiceManager mainServiceManager,
            IPermissionHelper permission,
            ILocalizationService localization,
            ISessionHelper session,
            IApiDDLHelper ddlHelper)
        {
            this.mainServiceManager = mainServiceManager;
            this.permission = permission;
            this.session = session;
            this.localization = localization;
            this.ddlHelper = ddlHelper;
        }

        #region ===================== Basic Functions (Add, Edit, Delete) =================
        [HttpPost("Search")]
        public async Task<ActionResult> Search(SysGroupFilterDto filter)
        {
            try
            {
                var chk = await permission.HasPermission(116, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                var items = await mainServiceManager.SysGroupService.GetAllVW(g => g.FacilityId == session.FacilityId
                && g.Isdel == false
                && (filter.SystemId == null || filter.SystemId == 0 || (g.SystemId != null && g.SystemId == filter.SystemId))
                && (string.IsNullOrEmpty(filter.GroupName) || (!string.IsNullOrEmpty(g.GroupName) && g.GroupName.Contains(filter.GroupName)))
                );
                if (items.Succeeded)
                {
                    var res = items.Data;

                    if (session.GroupId != 1)
                    {
                        var userGroup = await mainServiceManager.SysGroupService.GetById(session.GroupId);
                        if (userGroup.Succeeded && userGroup.Data != null)
                        {
                            res = res.Where(g => g.SystemId > 0 && g.SystemId == userGroup.Data.SystemId);
                        }
                        else
                        {
                            return Ok(userGroup);
                        }
                    }
                    var final = res.ToList();

                    List<SysGroupFilterDto> results = new List<SysGroupFilterDto>();
                    foreach (var item in final)
                    {
                        results.Add(new SysGroupFilterDto
                        {
                            GroupId = item.GroupId,
                            GroupName = item.GroupName,
                            SystemId = item.SystemId,
                            SystemName = item.SystemName,
                        });
                    }
                    return Ok(await Result<List<SysGroupFilterDto>>.SuccessAsync(results));
                }
                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetAlll SysGroupController, MESSAGE: {ex.Message}"));
            }
        }

        [HttpPost("Add")]
        public async Task<ActionResult> Add(SysGroupDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(116, PermissionType.Add);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.Get("Messages", "dataRequire")}"));

                var add = await mainServiceManager.SysGroupService.Add(obj);
                return Ok(add);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Add SysGroupController, MESSAGE: {ex.Message}"));
            }
        }

        [HttpPost("EditBasicData")]
        public async Task<ActionResult> EditBasicData(SysGroupEditDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(116, PermissionType.Edit);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                var update = await mainServiceManager.SysGroupService.Update(obj);
                return Ok(update);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in EditBasicData SysGroupController, MESSAGE: {ex.Message}"));
            }
        }

        [HttpGet("GetByIdForEdit")]
        public async Task<IActionResult> GetByIdForEdit(int id)
        {
            try
            {
                var chk = await permission.HasPermission(116, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (id <= 0)
                {
                    return Ok(await Result.FailAsync($"{localization.Get("Messages", "NoIdInUpdate")}"));
                }

                var groupData = await mainServiceManager.SysGroupService.GetForUpdate<SysGroupEditDto>(id);
                if (groupData.Succeeded)
                {
                    var chkHasAutoSys = await mainServiceManager.SysSystemService.GetOne(s => s.SystemId == 43 && s.Isdel == false);
                    if (chkHasAutoSys.Succeeded && chkHasAutoSys.Data != null)
                        groupData.Data.HasAutomationSys = true;

                    return Ok(groupData);
                }
                return Ok(groupData);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetByIdForEdit SysGroupController, MESSAGE: {ex.Message}"));
            }
        }

        [HttpDelete("Delete")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var chk = await permission.HasPermission(116, PermissionType.Delete);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (id <= 0)
                    return Ok(await Result.FailAsync($"{localization.Get("Messages", "NoIdInDelete")}"));

                var delete = await mainServiceManager.SysGroupService.Remove(id);
                return Ok(delete);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Delete SysGroupController, MESSAGE: {ex.Message}"));
            }
        }

        #endregion

        #region =========== Re-fill Tables in Partial Views (screens & forms data) ========
        [HttpGet("RefillTable")]
        public async Task<IActionResult> RefillTable(string screensId, int groupId, int systemId)
        {
            try
            {
                var ScreensArray = screensId.Split(',');
                List<SysScreenPermissionDtoVM> vm = new List<SysScreenPermissionDtoVM>();
                // نجلب الشاشات 
                var screenInstalled = await mainServiceManager.SysScreenInstalledService.GetAllVW(s => s.SystemId == systemId && ScreensArray.Contains(s.ParentId.ToString()) && s.IsDeleted == false);
                if (screenInstalled.Succeeded)
                {
                    foreach (var item in screenInstalled.Data)
                    {
                        var screenPermission = await mainServiceManager.SysScreenPermissionService.GetOne(p => p.ScreenId == item.ScreenId && p.GroupId == groupId);
                        if (screenPermission.Data != null)
                        {
                            var permission = screenPermission.Data;
                            //نعبي الصلاحيات كما هي،، حسب ما هو بالجدول
                            var SysScreenPermissionDto = new SysScreenPermissionDtoVM
                            {
                                ScreenId = item.ScreenId,
                                GroupId = groupId,
                                PriveId = permission.PriveId,
                                ScreenName = (session.Language == 1) ? item.ScreenName : item.ScreenName2,
                                ScreenShow = permission.ScreenShow ?? false,
                                ScreenAdd = permission.ScreenAdd ?? false,
                                ScreenEdit = permission.ScreenEdit ?? false,
                                ScreenDelete = permission.ScreenDelete ?? false,
                                ScreenPrint = permission.ScreenPrint ?? false,

                                ScreenView = permission.ScreenView ?? false,
                                ScreenApproval = permission.ScreenApproval ?? false,
                                ScreenExport = permission.ScreenExport ?? false,
                                ScreenImport = permission.ScreenImport ?? false,
                                ScreenReject = permission.ScreenReject ?? false,
                            };
                            vm.Add(SysScreenPermissionDto);
                        }
                        else
                        {
                            //اذا الشاشة لم تحفظ في جدول الصلاحيات بعد
                            var SysScreenPermissionDto = new SysScreenPermissionDtoVM
                            {
                                ScreenId = item.ScreenId,
                                GroupId = groupId,
                                ScreenName = item.ScreenName,
                                ScreenShow = false,
                                ScreenAdd = false,
                                ScreenEdit = false,
                                ScreenDelete = false,
                                ScreenPrint = false,
                                ScreenView = false,
                                ScreenApproval = false,
                                ScreenReject = false,
                                ScreenExport = false,
                                ScreenImport = false,
                            };
                            vm.Add(SysScreenPermissionDto);
                        }
                    }
                    return Ok(await Result<List<SysScreenPermissionDtoVM>>.SuccessAsync(vm));
                }

                return Ok(await Result.FailAsync($"{screenInstalled.Status.message}"));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in RefillTable SysGroupController, MESSAGE: {ex.Message}"));
            }
        }



        #endregion

        #region =========== Edit Permissions on Sceens & on Automation Forms ==============
        [HttpPost("EditPermissions")]
        public async Task<ActionResult> EditPermissions(List<SysScreenPermissionDtoVM> obj)
        {
            try
            {
                var chk = await permission.HasPermission(116, PermissionType.Edit);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.Get("Messages", "dataRequire")}"));

                var update = await mainServiceManager.SysScreenPermissionService.Update(obj);
                return Ok(update);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in EditPermissions SysGroupController, MESSAGE: {ex.Message}"));
            }
        }



        #endregion

        #region ============== Copying permission from another group ======================
        //[HttpPost("Copy")]
        //public async Task<IActionResult> Copy(CopyGroupVM obj)
        //{
        //    try
        //    {
        //        var chk = await permission.HasPermission(116, PermissionType.Edit);
        //        if (!chk)
        //            return Ok(await Result.AccessDenied("AccessDenied"));

        //        if (!ModelState.IsValid)
        //            return Ok(await Result.FailAsync($"{_localization.Get("Messages", "dataRequire")}"));

        //        var copy = await mainServiceManager.SysGroupService.Copy(obj);
        //        return Ok(copy);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(await Result.FailAsync($"====== Exp in Copy SysGroupController, MESSAGE: {ex.Message}"));
        //    }
        //}
        #endregion

        #region =========== Re-fill dropdown lists when change value ======================
        [HttpGet("GetParentScreens")]
        public async Task<IActionResult> GetParentScreens(int systemId)
        {
            try
            {
                if (systemId > 0)
                {
                    var list = new SelectList(new List<DDListItem<SysScreen>>());
                    list = await ddlHelper.GetAnyLis<SysScreen, long>(s => s.SystemId == Convert.ToInt32(systemId) && s.ParentId == s.ScreenId && s.Isdel == false, "ScreenId", (session.Language == 1) ? "ScreenName" : "ScreenName2");
                    return Ok(await Result<SelectList>.SuccessAsync(list));
                }

                return Ok(await Result.FailAsync("Invalid System Id"));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetParentScreens SysGroupController, MESSAGE: {ex.Message}"));
            }
        }


        #endregion

    }
}
