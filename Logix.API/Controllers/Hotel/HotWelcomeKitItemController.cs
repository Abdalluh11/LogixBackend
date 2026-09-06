using Logix.API.Helpers;
using Logix.Application.DTOs.Hotel;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Wrapper;
using Microsoft.AspNetCore.Mvc;

namespace Logix.API.Controllers.Hotel
{

    public class HotWelcomeKitItemController : BaseHotelController
    {
        private readonly IHotel_ServiceManager hotel_ServiceManager;
        private readonly IApiDDLHelper apiDDLHelper;
        private readonly ISysConfigurationHelper sysConfigurationHelper;

        public HotWelcomeKitItemController(IHotel_ServiceManager hotel_ServiceManager, IApiDDLHelper apiDDLHelper, ISysConfigurationHelper sysConfigurationHelper)
        {
            this.hotel_ServiceManager = hotel_ServiceManager;
            this.apiDDLHelper = apiDDLHelper;
            this.sysConfigurationHelper = sysConfigurationHelper;
        }

        [HttpPost("Add")]
        public async Task<IActionResult> Add(HotWelcomeKitItemDto entity)
        {
            if (entity == null) { return BadRequest("no data"); }

            var add = await hotel_ServiceManager.HotWelcomeKitItemService.Add(entity);
            return Ok(add);


        }

        [HttpPost("Eidt")]
        public async Task<IActionResult> Eidt(HotWelcomeKitItemEditDto entity)
        {
            if (entity == null) { return BadRequest("not found data"); }

            try
            {
                entity.ModifiedOn = DateTime.Now;

                var res = await hotel_ServiceManager.HotWelcomeKitItemService.Update(entity);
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
                var tt = await hotel_ServiceManager.HotWelcomeKitItemService.GetAll(x => x.IsDeleted == true);
                if (tt.Data != null)
                {
                    var result = tt.Data.AsQueryable().ToList();
                    // ... إكمال العملية
                    return Ok(await Result<List<HotWelcomeKitItemDto>>.SuccessAsync(result));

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

                var ff = await hotel_ServiceManager.HotWelcomeKitItemService.Remove(Id);
                return Ok($"seusse delete {Id}");

            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

    }

}
