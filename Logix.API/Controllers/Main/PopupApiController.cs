using Logix.API.Controllers.ViewModelFilter;
using Logix.Domain.ACC;
using Logix.Application.Common;
using Logix.Application.DTOs.ACC;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Wrapper;
using Microsoft.AspNetCore.Mvc;

namespace Logix.API.Controllers.Main
{
    //[Route("api/[controller]")]
    // [ApiController]
    public class PopupApiController : BaseMainApiController
    {
        private readonly IMainServiceManager mainServiceManager;
        private readonly IAccServiceManager accServiceManager;
        private readonly ISessionHelper session;
        private readonly ILocalizationService localization;
        public PopupApiController(
            IMainServiceManager mainServiceManager,
            IAccServiceManager accServiceManager,
            ISessionHelper session,
            ILocalizationService localization

            )
        {
            this.mainServiceManager = mainServiceManager;
            this.accServiceManager = accServiceManager;
            this.session = session;
            this.localization = localization;
        }




        [HttpGet("GetAccountNameByCode")]
        public async Task<IActionResult> GetAccountNameById(string code, int lang = 1)
        {
            try
            {
                if (string.IsNullOrEmpty(code))
                {
                    return Ok(await Result<object>.FailAsync($"Code is null or empty!"));
                }
                var getAcc = await accServiceManager.AccAccountService.GetOne(a => a.AccAccountCode == code);
                if (getAcc.Succeeded && getAcc.Data != null)
                {
                    var accName = "";
                    if (lang == 2)
                    {
                        accName = getAcc.Data.AccAccountName2 ?? getAcc.Data.AccAccountName ?? "";
                    }
                    else
                    {
                        accName = getAcc.Data.AccAccountName ?? getAcc.Data.AccAccountName2 ?? "";
                    }

                    return Ok(await Result<string>.SuccessAsync(accName, ""));
                }

                return Ok(getAcc);
            }
            catch (Exception exp)
            {
                return Ok(await Result<string>.FailAsync($"EXP, Message: {exp.Message}"));
            }
        }

        [HttpPost("GetAccountsPopUp")]
        public async Task<IActionResult> GetAccountsPopUp(AccAccountFilterDto filter)
        {
            var list = new List<AccAccountDto>();

            if (filter != null)
            {
                var accounts = await accServiceManager.AccAccountService.GetAll();
                if (accounts.Succeeded && accounts.Data != null)
                {
                    list.AddRange(accounts.Data.Where(a => a.IsDeleted == false));
                }

                if (!string.IsNullOrEmpty(filter.AccAccountName))
                {
                    list = list.Where(e => e.AccAccountName != null && e.AccAccountName.ToLower().Contains(filter.AccAccountName.ToLower())).ToList();
                }

                if (!string.IsNullOrEmpty(filter.AccAccountCode))
                {
                    list = list.Where(e => e.AccAccountCode != null && e.AccAccountCode.StartsWith(filter.AccAccountCode)).ToList();
                }

                return Ok(await Result<List<AccAccountDto>>.SuccessAsync(list));
            }
            else
            {
                var accounts = await accServiceManager.AccAccountService.GetAll();
                if (accounts.Succeeded && accounts.Data != null)
                {
                    return Ok(await Result<List<AccAccountDto>>.SuccessAsync(accounts.Data.Where(a => a.IsDeleted == false).ToList()));

                }

            }

            return Ok(await Result.SuccessAsync("no account founds"));

        }




        [HttpPost("GetCostCentersPopUp")]
        public async Task<IActionResult> GetCostCentersPopUp(AccCostCenterFilterDto filter)
        {
            try
            {
                if (filter != null)
                {
                    var list = new List<AccCostCenteHelpVw>();
                    var costCenters = await accServiceManager.AccCostCenteHelpVwService.GetAll(c => c.Isdel == false);
                    if (costCenters.Succeeded && costCenters.Data != null)
                    {
                        list.AddRange(costCenters.Data.ToList());
                    }

                    if (!string.IsNullOrEmpty(filter.CostCenterName))
                    {
                        list = list.Where(e => e.CostCenterName != null && e.CostCenterName.ToLower().Contains(filter.CostCenterName.ToLower())).ToList();
                    }

                    if (!string.IsNullOrEmpty(filter.CostCenterCode))
                    {
                        list = list.Where(e => e.CostCenterCode != null && e.CostCenterCode == filter.CostCenterCode).ToList();
                    }
                    return Ok(await Result<object>.SuccessAsync(list.Select(s => new { Id = s.CcId, Code = s.CostCenterCode, CostCenterName = s.CostCenterName, CostCenterName2 = s.CostCenterName2 }), ""));
                }
                else
                {
                    var getdata = await accServiceManager.AccCostCenterService.GetAll(e => e.IsDeleted == false);
                    if (getdata.Succeeded && getdata.Data != null)
                    {
                        return Ok(await Result<object>.SuccessAsync(getdata.Data.Select(s => new { Id = s.CcId, Code = s.CostCenterCode, CostCenterName = s.CostCenterName, CostCenterName2 = s.CostCenterName2 }), ""));
                    }
                    return Ok(getdata);
                }
            }
            catch (Exception exp)
            {
                return Ok(await Result<object>.FailAsync($"EXP, Message: {exp.Message}"));
            }



        }


        [HttpGet("GetCostCenterNameByCode")]
        public async Task<IActionResult> GetCostCenterNameByCode(string costCenterCode)
        {
            try
            {
                if (string.IsNullOrEmpty(costCenterCode))
                {
                    return Ok(await Result<object>.FailAsync($"costCenterCode is null or empty!"));
                }
                var getCostCenter = await accServiceManager.AccCostCenteHelpVwService.GetOneVW(a => a.CostCenterCode != null && a.CostCenterCode == costCenterCode && a.Isdel == false);
                if (getCostCenter.Succeeded && getCostCenter.Data != null)
                {
                    return Ok(await Result<object>.SuccessAsync(new { Id = getCostCenter.Data.CcId, Code = getCostCenter.Data.CostCenterCode, CostCenterName1 = getCostCenter.Data.CostCenterName, CostCenterName2 = getCostCenter.Data.CostCenterName2 }, ""));
                }

                return Ok(getCostCenter);
            }
            catch (Exception exp)
            {
                return Ok(await Result<string>.FailAsync($"EXP, Message: {exp.Message}"));
            }

        }

        [HttpGet("GetEmployeeNameByEmpId")]
        public async Task<IActionResult> GetEmployeeNameById(string empId)
        {
            var lang = session.Language;
            try
            {
                if (string.IsNullOrEmpty(empId))
                {
                    return Ok(await Result<object>.FailAsync($"EmpId is null or empty!"));
                }
                var getEmp = await mainServiceManager.InvestEmployeeService.GetOne(a => a.EmpId == empId);
                if (getEmp.Succeeded && getEmp.Data != null)
                {
                    var empName = "";
                    if (lang == 2)
                    {
                        empName = getEmp.Data.EmpName2 ?? getEmp.Data.EmpName ?? "";
                    }
                    else
                    {
                        empName = getEmp.Data.EmpName ?? getEmp.Data.EmpName2 ?? "";
                    }

                    return Ok(await Result<string>.SuccessAsync(empName, ""));
                }

                return Ok(getEmp);
            }
            catch (Exception exp)
            {
                return Ok(await Result<string>.FailAsync($"EXP, Message: {exp.Message}"));
            }

        }
        [HttpGet("GetEmployeeNameByEmpId")]
        public async Task<IActionResult> GetEmployeeNameById(long? empId)
        {
            var lang = session.Language;
            try
            {
                if (empId == null)
                {
                    return Ok(await Result<object>.FailAsync($"EmpId is null or empty!"));
                }
                var getEmp = await mainServiceManager.InvestEmployeeService.GetOne(a => a.Id == empId);
                if (getEmp.Succeeded && getEmp.Data != null)
                {
                    var empName = "";
                    if (lang == 2)
                    {
                        empName = getEmp.Data.EmpName2 ?? getEmp.Data.EmpName ?? "";
                    }
                    else
                    {
                        empName = getEmp.Data.EmpName ?? getEmp.Data.EmpName2 ?? "";
                    }

                    return Ok(await Result<string>.SuccessAsync(empName, ""));
                }

                return Ok(getEmp);
            }
            catch (Exception exp)
            {
                return Ok(await Result<string>.FailAsync($"EXP, Message: {exp.Message}"));
            }

        }
        [HttpPost("GetAccAccountsSubHelpe")]
        public async Task<IActionResult> GetAccAccountsSubHelpe(AccAccountsSubHelpeVMFilter filter)
        {
            try
            {
                var list = new List<AccAccountsSubHelpeVw>();

                var getEmp = await accServiceManager.AccAccountsSubHelpeVwService.GetAllVW(x => x.Isdel == false && x.FacilityId == session.FacilityId && x.IsActive == true);
                if (getEmp.Succeeded && getEmp.Data != null)
                {
                    list.AddRange(getEmp.Data.ToList());
                }

                if (!string.IsNullOrEmpty(filter.AccAccountName))
                {
                    list = list.Where(e => e.AccAccountName != null && e.AccAccountName.ToLower().Contains(filter.AccAccountName.ToLower())).ToList();
                }

                if (!string.IsNullOrEmpty(filter.Code))
                {
                    list = list.Where(e => e.AccAccountCode != null && e.AccAccountCode == filter.Code).ToList();
                }
                list.OrderBy(x => x.AccAccountCode);
                return Ok(await Result<object>.SuccessAsync(list.Select(s => new { Id = s.AccAccountId, Code = s.AccAccountCode, AccAccountName = s.AccAccountName, AccAccountName2 = s.AccAccountName2 }), ""));
            }
            catch (Exception exp)
            {
                return Ok(await Result<string>.FailAsync($"EXP, Message: {exp.Message}"));
            }
        }



    }
}
