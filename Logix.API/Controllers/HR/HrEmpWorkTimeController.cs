using Logix.API.Helpers;
using Logix.Application.DTOs.HR;
using Logix.Application.Interfaces.IServices;
using Microsoft.AspNetCore.Mvc;

namespace Logix.API.Controllers.HR
{
    public class HrEmpWorkTimeController : BaseHRApiController
    {
        private readonly IHrServiceManager hrServiceManager;
        private readonly IApiDDLHelper ddlHelper;
        private readonly ISysConfigurationHelper configurationHelper;

        public HrEmpWorkTimeController(IHrServiceManager hrServiceManager, IApiDDLHelper apiDDLHelper, ISysConfigurationHelper sysConfigurationHelper)
        {
            this.hrServiceManager = hrServiceManager;
            this.ddlHelper = apiDDLHelper;
            this.configurationHelper = sysConfigurationHelper;
        }
        [HttpPost("Add")]
        public async Task<IActionResult> Add(HrEmpWorkTimeDto entity)
        {
            if (entity == null) { return BadRequest("no data"); }

            try
            {
                var result = await hrServiceManager.HrEmpWorkTimeService.Add(entity);


                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }
    }
}
