using Logix.API.Helpers;
using Logix.Application.Common;
using Logix.Application.DTOs.Main;
using Logix.Application.Interfaces.IServices;
using Logix.Domain.Main;
using Logix.Application.Wrapper;
using Microsoft.AspNetCore.Mvc;

namespace Logix.API.Controllers.Main
{
    public class SysNotificationsMangController : BaseMainApiController
    {
        private readonly IMainServiceManager mainServiceManager;
        private readonly IPermissionHelper permission;
        private readonly IWebHostEnvironment env;
        private readonly ISessionHelper session;
        private readonly ILocalizationService localization;

        public SysNotificationsMangController(
           IMainServiceManager mainServiceManager,
           IPermissionHelper permission,
           IWebHostEnvironment env,
           ISessionHelper session,
           ILocalizationService localization)
        {
            this.mainServiceManager = mainServiceManager;
            this.permission = permission;
            this.env = env;
            this.session = session;
            this.localization = localization;
        }

        [HttpPost("Search")]
        public async Task<ActionResult> Search(SysNotificationsMangFilterDto filter)
        {
            try
            {
                var chk = await permission.HasPermission(432, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                var items = await mainServiceManager.SysNotificationsMangService.GetAllVW(n => !string.IsNullOrEmpty(n.Name) && !string.IsNullOrEmpty(filter.Name) ? n.Name.Contains(filter.Name) : true);
                if (items.Succeeded)
                {
                    var res = items.Data;

                    var final = res.ToList();

                    return Ok(await Result<List<SysNotificationsMangVw>>.SuccessAsync(final));
                }
                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Search SysNotificationsMang, MESSAGE: {ex.Message}"));
            }
        }

        [HttpPost("Add")]
        public async Task<ActionResult> Add(SysNotificationsMangDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(432, PermissionType.Add);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.Get("Messages", "dataRequire")}"));

                var add = await mainServiceManager.SysNotificationsMangService.Add(obj);
                return Ok(add);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Add SysNotificationsMang, MESSAGE: {ex.Message}"));
            }
        }

        [HttpPost("Edit")]
        public async Task<ActionResult> Edit(SysNotificationsMangEditDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(432, PermissionType.Edit);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.Get("Messages", "dataRequire")}"));

                var update = await mainServiceManager.SysNotificationsMangService.Update(obj);
                return Ok(update);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Edit SysNotificationsMang, MESSAGE: {ex.Message}"));
            }
        }

        [HttpGet("GetById")]
        public async Task<IActionResult> GetById(long id)
        {
            try
            {
                var chk = await permission.HasPermission(432, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (id <= 0)
                {
                    return Ok(await Result.FailAsync($"{localization.Get("Messages", "NoIdInUpdate")}"));
                }

                var item = await mainServiceManager.SysNotificationsMangService.GetOne(c => c.Id == id && c.IsDeleted == false);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetById SysNotificationsMang, MESSAGE: {ex.Message}"));
            }
        }

        [HttpGet("GetByIdForEdit")]
        public async Task<IActionResult> GetByIdForEdit(long id)
        {
            try
            {
                var chk = await permission.HasPermission(432, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (id <= 0)
                {
                    return Ok(await Result.FailAsync($"{localization.Get("Messages", "NoIdInUpdate")}"));
                }

                var item = await mainServiceManager.SysNotificationsMangService.GetForUpdate<SysNotificationsMangEditDto>(id);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetByIdForEdit SysNotificationsMang, MESSAGE: {ex.Message}"));
            }
        }

        [HttpDelete("Delete")]
        public async Task<IActionResult> Delete(long id)
        {
            try
            {
                var chk = await permission.HasPermission(432, PermissionType.Delete);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (id <= 0)
                    return Ok(await Result.FailAsync($"{localization.Get("Messages", "NoIdInDelete")}"));

                var delete = await mainServiceManager.SysNotificationsMangService.Remove(id);
                return Ok(delete);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Delete SysNotificationsMang, MESSAGE: {ex.Message}"));
            }
        }
    }
}
