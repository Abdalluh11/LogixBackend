using Logix.API.Helpers;
using Logix.Application.DTOs.SchoolSchedule;
using Logix.Application.Interfaces.IServices;
using Logix.Domain.SchoolSchedule;
using Logix.Application.Wrapper;
using Microsoft.AspNetCore.Mvc;

namespace Logix.API.Controllers.SchoolSchedule
{
    public class ScheduleController : BaseSchoolScheduleApiController
    {
        private readonly ISchoolScheduleServiceManager schoolScheduleManager;
        private readonly IApiDDLHelper apiDDLHelper;
        private readonly ISysConfigurationHelper sysConfigurationHelper;
        public ScheduleController(ISchoolScheduleServiceManager schoolScheduleManager, IApiDDLHelper apiDDLHelper, ISysConfigurationHelper sysConfigurationHelper)
        {
            this.schoolScheduleManager = schoolScheduleManager;
            this.apiDDLHelper = apiDDLHelper;
            this.sysConfigurationHelper = sysConfigurationHelper;
        }
        [HttpPost("Add")]
        public async Task<IActionResult> Add(TScheduleDto entity)
        {
            if (entity == null) { return BadRequest("No Data"); }
            try
            {
                var add = await schoolScheduleManager.TScheduleService.Add(entity);
                return Ok(add);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPost("Eidt")]
        public async Task<IActionResult> Eidt(TScheduleEditDto entity)
        {
            if (entity == null)
            {
                return BadRequest("not found data");
            }
            try
            {
                // entity.ModifiedOn = DateTime.Now;
                var res = await schoolScheduleManager.TScheduleService.Update(entity);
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
            var result = await schoolScheduleManager.TScheduleService.GetAllVW();
            return Ok(result);
        }
        //[HttpPost("Search")]
        //public async Task<IActionResult> Search(TScheduleSearchDto searchDto)
        //{
        //    try
        //    {
        //        // 1. جلب البيانات كاملة من الـ View
        //        searchDto.TeacherId ??= 0;
        //        searchDto.ClassRoomId ??= 0;
        //        var response = await schoolScheduleManager.TScheduleService.GetAllVW(x=>
        //        (searchDto.TeacherId==0 || x.TeacherId== searchDto.TeacherId)
        //        && (searchDto.ClassRoomId == 0 || x.ClassRoomId == searchDto.ClassRoomId)
        //        //&& (string.IsNullOrEmpty()| |)

        //            );

        //        if (response?.Data == null)
        //        {
        //            return Ok(await Result<List<TScheduleFullVw>>.SuccessAsync(new List<TScheduleFullVw>()));
        //        }

        //        var data = response.Data.AsQueryable();

        //        // 2. الفلترة حسب اليوم (إذا اختار المستخدم يوماً محدداً)
        //        if (!string.IsNullOrWhiteSpace(searchDto.DayName))
        //        {
        //            data = data.Where(s => s.DayName.Contains(searchDto.DayName));
        //        }
        //        if (!string.IsNullOrWhiteSpace(searchDto.SearchTerm))
        //        {
        //            string term = searchDto.SearchTerm.Trim().ToLower();

        //            data = data.Where(s =>
        //                (s.Period1 != null && s.Period1.ToLower().Contains(term)) ||
        //                (s.Period2 != null && s.Period2.ToLower().Contains(term)) ||
        //                (s.Period3 != null && s.Period3.ToLower().Contains(term)) ||
        //                (s.Period4 != null && s.Period4.ToLower().Contains(term)) ||
        //                (s.Period5 != null && s.Period5.ToLower().Contains(term)) ||
        //                (s.Period6 != null && s.Period6.ToLower().Contains(term)) ||
        //                (s.Period7 != null && s.Period7.ToLower().Contains(term))
        //            );
        //        }
        //        return Ok(await Result<List<TScheduleFullVw>>.SuccessAsync(data.ToList()));
        //    }
        //    catch (Exception ex)
        //    {
        //        // يمكنك إضافة ex.Message هنا لتتبع الخطأ برمجياً
        //        return StatusCode(500, "حدث خطأ أثناء الفلترة: " + ex.Message);
        //    }
        //}
        [HttpPost("Search")]
        public async Task<IActionResult> Search(TScheduleSearchDto searchDto)
        {
            try
            {
                var response = await schoolScheduleManager.TScheduleService.GetAllVW(x =>
                    (searchDto.TeacherId == 0 || x.TeacherId == searchDto.TeacherId) &&
                    (searchDto.ClassRoomId == 0 || x.ClassRoomId == searchDto.ClassRoomId)
                );
                if (searchDto.TeacherId == 0 && searchDto.ClassRoomId == 0)
                {
                    return BadRequest("يجب اختيار معلم أو شعبة على الأقل");
                }
                if (response?.Data == null)
                {
                    return Ok(await Result<List<TScheduleFullVw>>.SuccessAsync(new List<TScheduleFullVw>()));
                }

                var data = response.Data.AsQueryable();

                // فلترة اليوم
                //if (!string.IsNullOrWhiteSpace(searchDto.DayName))
                //{
                //    data = data.Where(s => s.DayName == searchDto.DayName);
                //}
                ////البحث داخل الحصص
                //if (!string.IsNullOrWhiteSpace(searchDto.SearchTerm))
                //{
                //    string term = searchDto.SearchTerm.Trim().ToLower();

                //    data = data.Where(s =>
                //        new[] { s.Period1, s.Period2, s.Period3, s.Period4, s.Period5, s.Period6, s.Period7 }
                //        .Any(p => !string.IsNullOrEmpty(p) && p.ToLower().Contains(term))
                //    );
                //}

                return Ok(await Result<List<TScheduleFullVw>>.SuccessAsync(data.ToList()));
            }
            catch (Exception ex)
            {
                return StatusCode(500, "حدث خطأ أثناء الفلترة: " + ex.Message);
            }
        }
        [HttpDelete("Delete")]
        public async Task<IActionResult> Delet(int Id)
        {
            if (Id == 0) { return BadRequest("not delet"); }
            try
            {
                var ff = await schoolScheduleManager.TScheduleService.Remove(Id);
                return Ok($"Success delete {Id}");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
