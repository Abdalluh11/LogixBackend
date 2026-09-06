using Logix.API.Helpers;
using Logix.Application.Common;
using Logix.Application.DTOs.Main;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Wrapper;
using Microsoft.AspNetCore.Mvc;

namespace Logix.API.Controllers.Main
{
    public class InvestBranchController : BaseMainApiController
    {
        private readonly IMainServiceManager mainServiceManager;
        private readonly IAccServiceManager accServiceManager;
        private readonly IPermissionHelper permission;
        private readonly IDDListHelper listHelper;
        private readonly ISessionHelper session;
        private readonly ILocalizationService localization;

        public InvestBranchController(IMainServiceManager mainServiceManager,
            IAccServiceManager accServiceManager,
            IPermissionHelper permission,
            IDDListHelper listHelper,
            ISessionHelper session,
            ILocalizationService localization)
        {
            this.mainServiceManager = mainServiceManager;
            this.accServiceManager = accServiceManager;
            this.permission = permission;
            this.listHelper = listHelper;
            this.session = session;
            this.localization = localization;
        }

        [HttpGet("GetAll")]
        public async Task<ActionResult> GetAll()
        {
            try
            {
                var chk = await permission.HasPermission(1, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                var items = await mainServiceManager.InvestBranchService.GetAll(c => c.Isdel == false);
                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetAlll InvestBranchController, MESSAGE: {ex.Message}"));
            }
        }

        [HttpPost("Search")]
        public async Task<ActionResult> Search(/*DataTableRequestModel request*/ InvestBranchFilterDto filter)
        {
            try
            {
                var chk = await permission.HasPermission(1, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                //var items = await mainServiceManager.InvestBranchService.GetAllVW();
                //if (items.Succeeded)
                //{
                //    var query = items.Data.Where(b => b.Isdel == false).OrderBy(s => s.BranchId).AsQueryable();

                //    var totalRecords = query.Count();

                //    // Apply pagination
                //    var filteredRecords = query.Skip(request.start).Take(request.length).ToList();

                //    // Prepare the response
                //    var response = new DataTableResponseModel<InvestBranchVw>
                //    {
                //        draw = request.draw,
                //        recordsTotal = totalRecords,
                //        recordsFiltered = totalRecords,
                //        data = filteredRecords
                //    };

                //    return Ok(await Result<DataTableResponseModel<InvestBranchVw>>.SuccessAsync(response, ""));
                //}

                var items = await mainServiceManager.InvestBranchService.GetAll(c => c.Isdel == false);
                if (items.Succeeded)
                {
                    if (filter == null)
                    {
                        return Ok(items);
                    }

                    var res = items.Data;

                    if (!string.IsNullOrEmpty(filter.BraName))
                        res = res.Where(c => !string.IsNullOrEmpty(c.BraName) && c.BraName.ToLower().Contains(filter.BraName.ToLower()) || !string.IsNullOrEmpty(c.BraName2) && c.BraName2.ToLower().Contains(filter.BraName.ToLower()));

                    if (filter.FacilityId > 0)
                    {
                        res = res.Where(c => c.FacilityId == filter.FacilityId);
                    }


                    var final = res.ToList();

                    return Ok(await Result<List<InvestBranchDto>>.SuccessAsync(final));
                }
                else
                {
                    return Ok(items);
                }
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Search InvestBranchController, MESSAGE: {ex.Message}"));
            }
        }

        [HttpPost("Add")]
        public async Task<ActionResult> Add(InvestBranchDto obj)
        {
            var chk = await permission.HasPermission(1, PermissionType.Add);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            if (!ModelState.IsValid)
            {
                return Ok(await Result.FailAsync($"{localization.Get("Resource","dataRequire")}"));
            }

            if (obj.Auto == false && string.IsNullOrEmpty(obj.BranchCode))
            {
                return Ok(await Result.FailAsync($"{localization.Get("Main", "BranchCode")}"));
            }
            try
            {
                if (!string.IsNullOrEmpty(obj.CostCenterCode))
                {
                    var getCostCenter = await accServiceManager.AccCostCenterService.GetAll(a => a.CostCenterCode == obj.CostCenterCode && a.IsDeleted == false);
                    if (getCostCenter.Succeeded && getCostCenter.Data.Any())
                    {
                        obj.CcId = (int)getCostCenter.Data.Single().CcId;
                    }
                    else
                    {
                        return Ok(await Result.FailAsync($"{localization.Get("Resource1","CostCenterNotExsists")}"));
                    }
                }

                var add = await mainServiceManager.InvestBranchService.Add(obj);
                if (add.Succeeded)
                {

                }
                return Ok(add);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Add InvestBranch, MESSAGE: {ex.Message}"));
            }
        }

        [HttpGet("GetById")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var chk = await permission.HasPermission(1, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (id <= 0)
                {
                    return Ok(await Result.FailAsync($"{localization.Get("Messages","NoIdInUpdate")}"));
                }

                var obj = new InvestBranchDto();
                var getBranch = await mainServiceManager.InvestBranchService.GetOne(b => b.BranchId == id && b.Isdel == false);
                if (getBranch.Succeeded)
                {
                    obj = getBranch.Data;
                    if (obj.CcId != 0)
                    {
                        //get costCenterCode by costCenterId to display it in view
                        var getCostCenter = await accServiceManager.AccCostCenterService.GetAll(a => a.CcId == obj.CcId);
                        if (getCostCenter.Succeeded && getCostCenter.Data != null)
                        {
                            obj.CostCenterCode = getCostCenter.Data.Single().CostCenterCode;
                            obj.CostCenterName = getCostCenter.Data.Single().CostCenterName;
                        }
                    }

                    return Ok(await Result<InvestBranchDto>.SuccessAsync(obj));
                }
                else
                {
                    return Ok(getBranch);
                }
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetById InvestBranch, MESSAGE: {ex.Message}"));
            }
        }

        [HttpGet("GetByIdForEdit")]
        public async Task<IActionResult> GetByIdForEdit(int id)
        {
            try
            {
                var chk = await permission.HasPermission(1, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));
                if (id <= 0)
                {
                    return Ok(await Result.FailAsync($"{localization.Get("Messages", "NoIdInUpdate")}"));
                }

                var obj = new InvestBranchDto();
                var getBranch = await mainServiceManager.InvestBranchService.GetForUpdate<InvestBranchDto>(id);
                if (getBranch.Succeeded)
                {
                    obj = getBranch.Data;
                    if (obj.CcId != 0)
                    {
                        //get costCenterCode by costCenterId to display it in view
                        var getCostCenter = await accServiceManager.AccCostCenterService.GetAll(a => a.CcId == obj.CcId);
                        if (getCostCenter.Succeeded && getCostCenter.Data != null)
                        {
                            obj.CostCenterCode = getCostCenter.Data.Single().CostCenterCode;
                            obj.CostCenterName = getCostCenter.Data.Single().CostCenterName;
                        }
                    }

                    return Ok(await Result<InvestBranchDto>.SuccessAsync(obj));
                }
                else
                {
                    return Ok(getBranch);
                }
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetByIdForEdit InvestBranch, MESSAGE: {ex.Message}"));
            }
        }

        [HttpPost("Edit")]
        public async Task<ActionResult> Edit(InvestBranchDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(1, PermissionType.Edit);
                if (!chk)
                {
                    return Ok(await Result.AccessDenied("AccessDenied"));
                }
                if (!ModelState.IsValid)
                {
                    return Ok(await Result.FailAsync($"{localization.Get("Messages", "dataRequire")}"));
                }

                if (!string.IsNullOrEmpty(obj.CostCenterCode))
                {
                    var getCostCenter = await accServiceManager.AccCostCenterService.GetAll(a => a.CostCenterCode == obj.CostCenterCode);
                    if (getCostCenter.Succeeded && getCostCenter.Data.Any())
                    {
                        obj.CcId = (int)getCostCenter.Data.Single().CcId;
                    }
                    else
                    {
                        return Ok(await Result.FailAsync($"{localization.Get("Resource1", "CostCenterNotExsists")}"));
                    }
                }
                else
                {
                    obj.CcId = 0;
                }

                var update = await mainServiceManager.InvestBranchService.Update(obj);
                return Ok(update);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Edit InvestBranch, MESSAGE: {ex.Message}"));
            }
        }

        [HttpDelete("Delete")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var chk = await permission.HasPermission(1, PermissionType.Delete);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (id <= 0)
                {
                    return Ok(await Result.FailAsync($"{localization.Get("Messages", "NoIdInDelete")}"));
                }

                var delete = await mainServiceManager.InvestBranchService.Remove(id);
                return Ok(delete);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Delete InvestBranch, MESSAGE: {ex.Message}"));
            }
        }


    }
}
