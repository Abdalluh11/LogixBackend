using Logix.API.Helpers;
using Logix.Application.Common;
using Logix.Application.DTOs.Main;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Wrapper;
using Microsoft.AspNetCore.Mvc;

namespace Logix.API.Controllers.Main
{
    public class SysPropertyValuesController : BaseMainApiController
    {
        private readonly IMainServiceManager mainServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ISessionHelper session;
        private readonly ILocalizationService localization;

        public SysPropertyValuesController(IMainServiceManager mainServiceManager,
            IPermissionHelper permission,
            ISessionHelper session,
            ILocalizationService localization)
        {
            this.mainServiceManager = mainServiceManager;
            this.permission = permission;
            this.session = session;
            this.localization = localization;
        }

        [HttpPost("Search")]
        public async Task<ActionResult> Search(SysPropertyValueFilterDto filter)
        {
            try
            {
                var chk = await permission.HasPermission(399, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                var allSystems = await mainServiceManager.SysSystemService.GetAll(s => s.SystemId, s => s.Isdel == false);
                if (allSystems.Succeeded)
                {
                    var items = await mainServiceManager.SysPropertyValueService.GetAllVW(p => allSystems.Data.Contains(p.SystemId ?? 0) && p.FacilityId == session.FacilityId);
                    if (items.Succeeded)
                    {
                        var res = items.Data.AsQueryable();

                        if (!string.IsNullOrEmpty(filter.PropertyName))
                            res = res.Where(t => !string.IsNullOrEmpty(t.PropertyName) && t.PropertyName.Contains(filter.PropertyName));

                        if (filter.SystemId > 0)
                            res = res.Where(t => t.SystemId != null && t.SystemId.Equals(filter.SystemId));

                        var resList = res.ToList();
                        List<SysPropertyValueFilterDto> final = new List<SysPropertyValueFilterDto>();
                        foreach (var item in resList)
                        {
                            final.Add(new SysPropertyValueFilterDto
                            {
                                Id = item.Id,
                                PropertyCode = item.PropertyCode,
                                PropertyValue = item.PropertyValue,
                                PropertyName = item.PropertyName,
                                SystemId = item.SystemId,
                                SystemName = session.Language == 1 ? item.SystemName : item.SystemName2,
                                Description = item.Description,
                            });
                        }
                        return Ok(await Result<List<SysPropertyValueFilterDto>>.SuccessAsync(final));
                    }
                    return Ok(items);
                }
                return Ok(allSystems);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Search SysPropertyValuesController, MESSAGE: {ex.Message}"));
            }
        }

        [HttpPost("Add")]
        public async Task<ActionResult> Add(SysPropertyValueDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(821, PermissionType.Add);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.Get("Messages", "dataRequire")}"));

                var add = await mainServiceManager.SysPropertyValueService.Add(obj);
                return Ok(add);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Add SysPropertyValuesController, MESSAGE: {ex.Message}"));
            }
        }

        [HttpPost("Edit")]
        public async Task<ActionResult> Edit(SysPropertyValueDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(821, PermissionType.Edit);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.Get("Messages", "dataRequire")}"));

                var update = await mainServiceManager.SysPropertyValueService.Update(obj);
                return Ok(update);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Edit SysPropertyValuesController, MESSAGE: {ex.Message}"));
            }
        }


        [HttpGet("GetByIdForEdit")]
        public async Task<IActionResult> GetByIdForEdit(long id)
        {
            try
            {
                var chk = await permission.HasPermission(821, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (id <= 0)
                {
                    return Ok(await Result.FailAsync($"{localization.Get("Messages", "NoIdInUpdate")}"));
                }

                var item = await mainServiceManager.SysPropertyValueService.GetForUpdate<SysPropertyValueDto>(id);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetByIdForEdit SysPropertyValuesController, MESSAGE: {ex.Message}"));
            }
        }
    }
}
