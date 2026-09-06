using Logix.API.Controllers.ViewModelFilter;
using Logix.API.Helpers;
using Logix.Application.DTOs.HR;
using Logix.Domain.HR;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Wrapper;
using Microsoft.AspNetCore.Mvc;
using Logix.Application.Common;

namespace Logix.API.Controllers.HR
{
    public class HolldeController : BaseHRApiController
    {
        private readonly IHrServiceManager hrServiceManager;
        private readonly IApiDDLHelper ddlHelper;
        private readonly ISysConfigurationHelper configurationHelper;

        public HolldeController(IHrServiceManager hrServiceManager, IApiDDLHelper apiDDLHelper, ISysConfigurationHelper sysConfigurationHelper)
        {
            this.hrServiceManager = hrServiceManager;
            this.ddlHelper = apiDDLHelper;
            this.configurationHelper = sysConfigurationHelper;
        }

        [HttpPost("Add")]
        public async Task<IActionResult> Add(HrHolidayDto entity)
        {
            if (entity == null) { return BadRequest("no data"); }

            await hrServiceManager.HrHolidayService.Add(entity);


            return Ok(entity);


        }

        [HttpPost("Eidt")]
        public async Task<IActionResult> Eidt(HrHolidayEditDto entity)
        {
            if (entity == null) { return BadRequest("not found data"); }

            try
            {
                entity.ModifiedOn = DateTime.Now;

                var entt = await hrServiceManager.HrHolidayService.Update(entity);
                if (entt.Succeeded)
                {
                    return Ok(await Result<object>.SuccessAsync(entt));
                }
                else
                {
                    return BadRequest("فشل التعديل الايوج عطلة تمتلك هادا التعريف");
                }

            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var tt = await hrServiceManager.HrHolidayService.GetAll(u => u.IsDeleted == true);
                var result = tt.Data.AsQueryable().ToList();
                var rr = await hrServiceManager.HrHolidayService.GetAllVW(u => u.IsDeleted == false);
                var rrr = rr.Data.AsQueryable().ToList();
                return Ok(await Result<List<HrHolidayVw>>.SuccessAsync(rrr));

            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }

        [HttpPost("Delet")]
        public async Task<IActionResult> Delet(long Id)
        {
            if (Id == 0) { return BadRequest("not delet"); }
            try
            {

                var ff = await hrServiceManager.HrHolidayService.Remove(Id);
                return Ok($"seusse delet {Id}");

            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("Filter")]

        public async Task<IActionResult> Filter(FiltrHolde filter)
        {
            //if(filter == null) { return BadRequest("not found filter"); }
            //if(filter.HolidayName == null) { return BadRequest("nod is faledd"); }
            //if(filter.HolidayDateFrom == null) { return BadRequest("No data imta"); }

            //var test = DateHelper.StringToDate1();
            var ftt = await hrServiceManager.HrHolidayService.GetAll(x => x.IsDeleted == true);
            var result = ftt.Data.ToList();


            if (!string.IsNullOrEmpty(filter.HolidayDateFrom))
            {
                result = result.Where(x => DateHelper.StringToDate1(x.HolidayDateFrom) >= DateHelper.StringToDate1(filter.HolidayDateFrom) || string.IsNullOrEmpty(filter.HolidayName)).ToList();
            }
            if (!string.IsNullOrEmpty(filter.HolidayName))
            {
                result = result.Where(x => x.HolidayName.ToLower().Contains(filter.HolidayName.ToLower())).ToList();
            }

            if (result.Count() > 0)
            {

                return Ok(await Result<List<HrHolidayDto?>>.SuccessAsync(result));
            }
            return Ok(await Result<List<HrHolidayDto?>>.SuccessAsync(result));


        }
        [HttpGet("SelectList")]

        public async Task<IActionResult> SelectList()
        {
            var ddf = await hrServiceManager.HrHolidayService.GetAll();
            var result = ddf.Data.ToList();
            var li = new List<SelectListHolday>();
            foreach (var d in result)
            {
                var liItem = new SelectListHolday();
                liItem.HolidayName = d.HolidayName;
                liItem.Id = d.HolidayId;

                li.Add(liItem);

            }
            return Ok(li);


        }



    }
}
