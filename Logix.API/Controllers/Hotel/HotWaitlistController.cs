using Logix.API.Helpers;
using Logix.Application.DTOs.Hotel;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Wrapper;
using Microsoft.AspNetCore.Mvc;

namespace Logix.API.Controllers.Hotel
{

    public class HotWaitlistController : BaseHotelController
    {
        private readonly IHotel_ServiceManager hotel_ServiceManager;
        private readonly IApiDDLHelper apiDDLHelper;
        private readonly ISysConfigurationHelper sysConfigurationHelper;

        public HotWaitlistController(IHotel_ServiceManager hotel_ServiceManager, IApiDDLHelper apiDDLHelper, ISysConfigurationHelper sysConfigurationHelper)
        {
            this.hotel_ServiceManager = hotel_ServiceManager;
            this.apiDDLHelper = apiDDLHelper;
            this.sysConfigurationHelper = sysConfigurationHelper;
        }


        [HttpPost("Add")]
        public async Task<IActionResult> Add(HotWaitlistDto entity)
        {
            if (entity == null) { return BadRequest("No Data"); }

            var add = await hotel_ServiceManager.HotWaitlistService.Add(entity);
            return Ok(add);


        }



        [HttpPost("Eidt")]
        public async Task<IActionResult> Eidt(HotWaitlistEditDto entity)
        {
            if (entity == null)
            {
                return BadRequest("not found data");
            }

            try
            {
                entity.ModifiedOn = DateTime.Now;

                var res = await hotel_ServiceManager.HotWaitlistService.Update(entity);
                if (res.Succeeded)
                {
                    return Ok(await Result<object>.SuccessAsync(res));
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
                var tt = await hotel_ServiceManager.HotWaitlistService.GetAll();
                var result = tt.Data.ToList(); // يمكن حذف .AsQueryable() إذا كانت غير ضرورية

                return Ok(await Result<List<HotWaitlistDto>>.SuccessAsync(result));

            }
            catch (Exception ex)
            {
                // الأفضل تسجيل الخطأ هنا باستخدام Logger

                // نُرجع 500 للإشارة إلى خطأ داخلي في الخادم
                return StatusCode(500, "حدث خطأ غير متوقع في الخادم.");
            }

        }

        [HttpPost("Delete")]
        public async Task<IActionResult> Delet(long Id)
        {
            if (Id == 0) { return BadRequest("not delet"); }
            try
            {

                var ff = await hotel_ServiceManager.HotWaitlistService.Remove(Id);
                return Ok($"Success delete {Id}");

            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

    }
}
