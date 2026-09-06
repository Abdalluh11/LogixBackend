using Logix.API.Helpers;
using Logix.Domain.ACC;
using Logix.Application.Common;
using Logix.Application.DTOs.ACC;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Wrapper;
using Microsoft.AspNetCore.Mvc;

namespace Logix.API.Controllers.Main
{
    public class AutoCompleteApiController : BaseMainApiController
    {
        private readonly IMainServiceManager mainServiceManager;
        private readonly IAccServiceManager accServiceManager;
        private readonly IPermissionHelper permission;
        private readonly IDDListHelper listHelper;
        private readonly ISysConfigurationHelper configurationHelper;
        private readonly IScreenPropertiesHelper screenPropertiesHelper;
        private readonly ISessionHelper session;
        public AutoCompleteApiController(
            IMainServiceManager mainServiceManager,
            IAccServiceManager accServiceManager,

            IPermissionHelper permission,
            ISessionHelper session,
            IDDListHelper listHelper,
            ISysConfigurationHelper configurationHelper,
            IScreenPropertiesHelper screenPropertiesHelper

            )
        {
            this.mainServiceManager = mainServiceManager;
            this.accServiceManager = accServiceManager;

            this.permission = permission;
            this.listHelper = listHelper;
            this.configurationHelper = configurationHelper;
            this.screenPropertiesHelper = screenPropertiesHelper;
            this.session = session;
        }

        #region ================ Accounts ==================
        [HttpGet("GetAccountsByNameOrCode")]
        public async Task<IActionResult> GetAccountsByNameOrCode(string? nameOrCode)
        {
            try
            {
                var list = new List<AccAccountDto>();
                var accounts = await accServiceManager.AccAccountService.GetAll();
                if (accounts.Succeeded && accounts.Data != null)
                {
                    list.AddRange(accounts.Data.Where(a => a.IsDeleted == false));
                }

                if (!string.IsNullOrEmpty(nameOrCode))
                {
                    list = list.Where(e => (e.AccAccountCode != null && e.AccAccountCode.ToLower().Contains(nameOrCode.ToLower())) || (e.AccAccountName != null && e.AccAccountName.ToLower().Contains(nameOrCode.ToLower()))).ToList();
                }
                return Ok(await Result<object>.SuccessAsync(list.Select(s => new { AccAccountId = s.AccAccountId, AccAccountCode = s.AccAccountCode, AccAccountName = s.AccAccountName, AccAccountName2 = s.AccAccountName2 }), ""));
            }
            catch (Exception exp)
            {
                return Ok(await Result<object>.FailAsync($"EXP, Message: {exp.Message}"));
            }

        }

        [HttpGet("GetAccountsByCode")]
        public async Task<IActionResult> GetAccountsByCode(string? code)
        {
            try
            {
                var list = new List<AccAccountDto>();
                var accounts = await accServiceManager.AccAccountService.GetAll();
                if (accounts.Succeeded && accounts.Data != null)
                {
                    list.AddRange(accounts.Data.Where(a => a.IsDeleted == false));
                }

                if (!string.IsNullOrEmpty(code))
                {
                    list = list.Where(e => e.AccAccountCode != null && e.AccAccountCode.ToLower().Contains(code.ToLower())).ToList();
                }
                return Ok(await Result<object>.SuccessAsync(list.Select(s => new { AccAccountId = s.AccAccountId, AccAccountCode = s.AccAccountCode, AccAccountName = s.AccAccountName, AccAccountName2 = s.AccAccountName2 }), ""));
            }
            catch (Exception exp)
            {
                return Ok(await Result<object>.FailAsync($"EXP, Message: {exp.Message}"));
            }
        }

        [HttpGet("GetAccountsByName")]
        public async Task<IActionResult> GetAccountsByName(string? name)
        {
            try
            {
                var list = new List<AccAccountDto>();
                var accounts = await accServiceManager.AccAccountService.GetAll();
                if (accounts.Succeeded && accounts.Data != null)
                {
                    list.AddRange(accounts.Data.Where(a => a.IsDeleted == false));
                }

                if (!string.IsNullOrEmpty(name))
                {
                    list = list.Where(e => e.AccAccountName != null && e.AccAccountName.ToLower().Contains(name.ToLower())).ToList();
                }
                return Ok(await Result<object>.SuccessAsync(list.Select(s => new { AccAccountId = s.AccAccountId, AccAccountCode = s.AccAccountCode, AccAccountName = s.AccAccountName, AccAccountName2 = s.AccAccountName2 }), ""));
            }
            catch (Exception exp)
            {
                return Ok(await Result<object>.FailAsync($"EXP, Message: {exp.Message}"));
            }

        }
        [HttpGet("GetAccAccountsSubHelpeByCode")]
        public async Task<IActionResult> GetAccAccountsSubHelpeByCode(string? code)
        {
            try
            {
                if (string.IsNullOrEmpty(code))
                    code = "";

                var list = new List<AccAccountsSubHelpeVw>();

                var getEmp = await accServiceManager.AccAccountsSubHelpeVwService.GetAllVW(x => x.AccAccountCode == code && x.Isdel == false && x.FacilityId == session.FacilityId && x.IsActive == true);
                if (getEmp.Succeeded && getEmp.Data != null)
                {
                    list.AddRange(getEmp.Data.Where(a => a.Isdel == false));
                }


                return Ok(await Result<object>.SuccessAsync(list.Select(s => new { Id = s.AccAccountId, Code = s.AccAccountCode, AccAccountName = s.AccAccountName, AccAccountName2 = s.AccAccountName2 }), ""));
            }
            catch (Exception exp)
            {
                return Ok(await Result<string>.FailAsync($"EXP, Message: {exp.Message}"));
            }
        }

        #endregion



    }
}
