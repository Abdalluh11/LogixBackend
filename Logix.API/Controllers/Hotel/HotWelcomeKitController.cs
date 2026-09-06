using Logix.API.Helpers;
using Logix.Application.DTOs.Hotel;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Wrapper;
using Microsoft.AspNetCore.Mvc;

namespace Logix.API.Controllers.Hotel
{

    public class HotWelcomeKitController : BaseHotelController
    {
        private readonly IHotel_ServiceManager hotel_ServiceManager;
        private readonly IApiDDLHelper apiDDLHelper;
        private readonly ISysConfigurationHelper sysConfigurationHelper;

        public HotWelcomeKitController(IHotel_ServiceManager hotel_ServiceManager, IApiDDLHelper apiDDLHelper, ISysConfigurationHelper sysConfigurationHelper)
        {
            this.hotel_ServiceManager = hotel_ServiceManager;
            this.apiDDLHelper = apiDDLHelper;
            this.sysConfigurationHelper = sysConfigurationHelper;
        }

        [HttpPost("Add")]
        public async Task<IActionResult> Add(HotWelcomeKitDto entity)
        {
            if (entity == null) { return BadRequest("No Data"); }

            var add = await hotel_ServiceManager.HotWelcomeKitService.Add(entity);
            return Ok(add);


        }

        [HttpPost("Eidt")]
        public async Task<IActionResult> Eidt(HotWelcomeKitEditDto entity)
        {
            if (entity == null) { return BadRequest("not found data"); }

            try
            {
                entity.ModifiedOn = DateTime.Now;

                var res = await hotel_ServiceManager.HotWelcomeKitService.Update(entity);
                if (res.Succeeded)
                {
                    return Ok(await Result<object>.SuccessAsync(res, "تم تعديل البيانات بنجاح"));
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
                var tt = await hotel_ServiceManager.HotWelcomeKitService.GetAll();
                if (tt.Data != null)
                {
                    var result = tt.Data.AsQueryable().ToList();


                    return Ok(await Result<List<HotWelcomeKitDto>>.SuccessAsync(result));
                }
                else
                {
                    // التعامل مع الحالة عندما تكون البيانات المرجعة خالية
                    return NotFound("لم يتم العثور على بيانات.");
                }



            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }

        [HttpPost("Delete")]
        public async Task<IActionResult> Delet(long Id)
        {
            if (Id == 0) { return BadRequest("not delet"); }
            try
            {

                var ff = await hotel_ServiceManager.HotWelcomeKitService.Remove(Id);
                return Ok($"Success delete {Id}");

            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
