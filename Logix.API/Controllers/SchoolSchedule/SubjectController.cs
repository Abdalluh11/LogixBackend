using Logix.API.Helpers;
using Logix.Application.DTOs.SchoolSchedule;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Wrapper;
using Microsoft.AspNetCore.Mvc;

namespace Logix.API.Controllers.SchoolSchedule
{
    public class SubjectController : BaseSchoolScheduleApiController
    {
        private readonly ISchoolScheduleServiceManager scheduleServiceManager;
        private readonly IApiDDLHelper apiDDLHelper;
        private readonly ISysConfigurationHelper sysConfigurationHelper;
        public SubjectController(ISchoolScheduleServiceManager scheduleServiceManager, IApiDDLHelper apiDDLHelper, ISysConfigurationHelper sysConfigurationHelper)
        {
            this.scheduleServiceManager = scheduleServiceManager;
            this.apiDDLHelper = apiDDLHelper;
            this.sysConfigurationHelper = sysConfigurationHelper;
        }
        [HttpPost("Add")]
        public async Task<IActionResult> Add(TSubjectDto entity)
        {
            if (entity == null) { return BadRequest("No Data"); }
            try
            {
                var add = await scheduleServiceManager.SubjectService.Add(entity);
                return Ok(add);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPost("Eidt")]
        public async Task<IActionResult> Eidt(TSubjectEditDto entity)
        {
            if (entity == null)
            {
                return BadRequest("not found data");
            }
            try
            {
                // entity.ModifiedOn = DateTime.Now;
                var res = await scheduleServiceManager.SubjectService.Update(entity);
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
                var tt = await scheduleServiceManager.SubjectService.GetAll();
                var result = tt.Data.ToList(); // يمكن حذف .AsQueryable() إذا كانت غير ضرورية
                return Ok(await Result<List<TSubjectDto>>.SuccessAsync(result));
            }
            catch (Exception)
            {

                return StatusCode(500, "حدث خطأ غير متوقع في الخادم.");
            }
        }
        [HttpPost("Search")]
        public async Task<IActionResult> Search(TSubjectfilterDto obj)
        {
            try
            {
                // جلب البيانات بالكامل أولاً
                var response = await scheduleServiceManager.SubjectService.GetAll();
                if (response == null || response.Data == null)
                {
                    return Ok(await Result<List<TSubjectDto>>.SuccessAsync(new List<TSubjectDto>()));
                }
                var data = response.Data;
                // التحقق مما إذا كان نص البحث فارغاً
                if (string.IsNullOrWhiteSpace(obj.Name))
                {
                    return Ok(await Result<List<TSubjectDto>>.SuccessAsync(data.ToList()));
                }
                // عملية الفلترة (يمكنك تغيير Name لتناسب الحقل الموجود في TSchoolsDto)
                var filteredResult = data
                    .Where(s => s.Name != null && s.Name.Contains(obj.Name, StringComparison.OrdinalIgnoreCase))
                    .ToList();

                return Ok(await Result<List<TSubjectDto>>.SuccessAsync(filteredResult));
            }
            catch (Exception)
            {
                // يمكنك تسجيل الخطأ هنا (Logging)
                return StatusCode(500, "حدث خطأ غير متوقع أثناء عملية البحث.");
            }
        }
        [HttpGet("GetByIdForEdit")]
        public async Task<IActionResult> GetByIdForEdit(int Id)
        {
            if (Id == 0) { return BadRequest("لايوجد بيانات "); }
            try
            {
                var tt = await scheduleServiceManager.SubjectService.GetById(Id);
                // var result = tt..ToList(); // يمكن حذف .AsQueryable() إذا كانت غير ضرورية
                return Ok(tt);
            }
            catch (Exception)
            {
                return StatusCode(500, "حدث خطأ غير متوقع في الخادم.");
            }
        }

        [HttpDelete("Delete")]
        public async Task<IActionResult> Delet(int Id)
        {
            if (Id == 0) { return BadRequest("not delet"); }
            try
            {
                var ff = await scheduleServiceManager.SubjectService.Remove(Id);
                return Ok($"Success delete {Id}");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}