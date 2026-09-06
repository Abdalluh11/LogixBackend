using Logix.API.Helpers;
using Logix.Application.DTOs.SchoolSchedule;
using Logix.Application.Interfaces.IServices;
using Logix.Domain.SchoolSchedule;
using Logix.Application.Wrapper;
using Microsoft.AspNetCore.Mvc;

namespace Logix.API.Controllers.SchoolSchedule
{

    public class ClassRoomController : BaseSchoolScheduleApiController
    {
        private readonly ISchoolScheduleServiceManager schoolScheduleManager;
        private readonly IApiDDLHelper apiDDLHelper;
        private readonly ISysConfigurationHelper sysConfigurationHelper;
        public ClassRoomController(ISchoolScheduleServiceManager schoolScheduleManager, IApiDDLHelper apiDDLHelper, ISysConfigurationHelper sysConfigurationHelper)
        {
            this.schoolScheduleManager = schoolScheduleManager;
            this.apiDDLHelper = apiDDLHelper;
            this.sysConfigurationHelper = sysConfigurationHelper;
        }

        [HttpPost("Add")]
        public async Task<IActionResult> Add(TClassRoomDto entity)
        {
            if (entity == null) { return BadRequest("No Data"); }
            try
            {
                var add = await schoolScheduleManager.TClassRoomService.Add(entity);
                return Ok(add);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("Eidt")]
        public async Task<IActionResult> Eidt(TClassRoomEditDto entity)
        {
            if (entity == null)
            {
                return BadRequest("not found data");
            }
            try
            {
                // entity.ModifiedOn = DateTime.Now;
                var res = await schoolScheduleManager.TClassRoomService.Update(entity);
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

        [HttpGet("GetVw")]
        public async Task<IActionResult> GetAllVW()
        {
            var result = await schoolScheduleManager.TClassRoomService.GetAllVW();
            return Ok(result);
        }

        [HttpGet("GetByIdForEdit")]
        public async Task<IActionResult> GetByIdForEdit(int Id)
        {
            if (Id == 0) { return BadRequest("لايوجد بيانات "); }
            try
            {
                var tt = await schoolScheduleManager.TClassRoomService.GetById(Id);
                // var result = tt..ToList(); // يمكن حذف .AsQueryable() إذا كانت غير ضرورية
                return Ok(tt);
            }
            catch (Exception)
            {
                return StatusCode(500, "حدث خطأ غير متوقع في الخادم.");
            }
        }

        //[HttpPost("Search")]
        [HttpPost("Search")]
        public async Task<IActionResult> Search([FromBody] TClassScheduleVw obj)
        {
            try
            {
                if (obj == null || obj.ClassRoomId <= 0)
                {
                    return Ok(await Result<List<TClassScheduleVw>>.FailAsync("يرجى اختيار شعبة صحيحة للبحث."));
                }
                // استدعاء السيرفس (تأكد أن الدالة في السيرفس ترجع List<TClassScheduleVw>)
                var result = await schoolScheduleManager.TClassScheduleService.GetById(obj.ClassRoomId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"حدث خطأ أثناء جلب جدول الشعبة: {ex.Message}");
            }
        }

        [HttpDelete("Delete")]
        public async Task<IActionResult> Delet(int Id)
        {
            if (Id == 0) { return BadRequest("not delet"); }
            try
            {
                var ff = await schoolScheduleManager.TClassRoomService.Remove(Id);
                return Ok($"Success delete {Id}");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
