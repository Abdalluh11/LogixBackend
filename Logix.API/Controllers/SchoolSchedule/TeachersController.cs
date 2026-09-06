using Logix.API.Helpers;
using Logix.Application.DTOs.SchoolSchedule;
using Logix.Application.Interfaces.IServices;
using Logix.Domain.SchoolSchedule;
using Logix.Application.Wrapper;
using Microsoft.AspNetCore.Mvc;

namespace Logix.API.Controllers.SchoolSchedule
{
    public class TeachersController : BaseSchoolScheduleApiController
    {
        private readonly ISchoolScheduleServiceManager schoolScheduleManager;
        private readonly IApiDDLHelper apiDDLHelper;
        private readonly ISysConfigurationHelper sysConfigurationHelper;
        public TeachersController(ISchoolScheduleServiceManager schoolScheduleManager, IApiDDLHelper apiDDLHelper, ISysConfigurationHelper sysConfigurationHelper)
        {
            this.schoolScheduleManager = schoolScheduleManager;
            this.apiDDLHelper = apiDDLHelper;
            this.sysConfigurationHelper = sysConfigurationHelper;
        }

        [HttpPost("Add")]
        public async Task<IActionResult> Add(TTeacherDto entity)
        {
            if (entity == null) { return BadRequest("No Data"); }
            try
            {
                var add = await schoolScheduleManager.TeacherService.Add(entity);
                return Ok(add);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("Eidt")]
        public async Task<IActionResult> Eidt(TTeacherEditDto entity)
        {
            if (entity == null)
            {
                return BadRequest("not found data");
            }
            try
            {
                var res = await schoolScheduleManager.TeacherService.Update(entity);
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

        [HttpGet("GetByIdForEdit")]
        public async Task<IActionResult> GetByIdForEdit(int Id)
        {
            if (Id == 0) { return BadRequest("لايوجد بيانات "); }
            try
            {
                var tt = await schoolScheduleManager.TeacherService.GetById(Id);
                // var result = tt..ToList(); // يمكن حذف .AsQueryable() إذا كانت غير ضرورية
                return Ok(tt);
            }
            catch (Exception)
            {
                return StatusCode(500, "حدث خطأ غير متوقع في الخادم.");
            }
        }
        [HttpGet("GetVw")]
        public async Task<IActionResult> GetAllVW()
        {
            var result = await schoolScheduleManager.TeacherService.GetAllVW();
            return Ok(result);
        }

        [HttpDelete("Delete")]
        public async Task<IActionResult> Delet(int Id)
        {
            if (Id == 0) { return BadRequest("not delet"); }
            try
            {
                var ff = await schoolScheduleManager.TeacherService.Remove(Id);
                return Ok($"Success delete {Id}");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPost("Search")]
        public async Task<IActionResult> Search(TTecherVw obj)
        {
            try
            {
                // جلب البيانات بالكامل أولاً
                var response = await schoolScheduleManager.TeacherService.GetAllVW();
                if (response == null || response.Data == null)
                {
                    return Ok(await Result<List<TTeacherDto>>.SuccessAsync(new List<TTeacherDto>()));
                }
                var data = response.Data;
                // التحقق مما إذا كان نص البحث فارغاً
                if (string.IsNullOrWhiteSpace(obj.FullInfo))
                {
                    return Ok(await Result<List<TTecherVw>>.SuccessAsync(data.ToList()));
                }
                var filteredResult = data
                    .Where(s => s.FullInfo != null && s.FullInfo.Contains(obj.FullInfo, StringComparison.OrdinalIgnoreCase))
                    .ToList();

                return Ok(await Result<List<TTecherVw>>.SuccessAsync(filteredResult));
            }
            catch (Exception)
            {
                // يمكنك تسجيل الخطأ هنا (Logging)
                return StatusCode(500, "حدث خطأ غير متوقع أثناء عملية البحث.");
            }
        }
    }
}