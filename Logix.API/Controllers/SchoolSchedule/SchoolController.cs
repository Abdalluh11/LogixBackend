using Logix.API.Helpers;
using Logix.Application.DTOs.SchoolSchedule;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Wrapper;
using Microsoft.AspNetCore.Mvc;

namespace Logix.API.Controllers.SchoolSchedule
{
    public class SchoolController : BaseSchoolScheduleApiController
    {
        private readonly ISchoolScheduleServiceManager scheduleServiceManager;
        private readonly IApiDDLHelper apiDDLHelper;
        private readonly ISysConfigurationHelper sysConfigurationHelper;
        public SchoolController(ISchoolScheduleServiceManager scheduleServiceManager, IApiDDLHelper apiDDLHelper, ISysConfigurationHelper sysConfigurationHelper)
        {
            this.scheduleServiceManager = scheduleServiceManager;
            this.apiDDLHelper = apiDDLHelper;
            this.sysConfigurationHelper = sysConfigurationHelper;
        }
        [HttpPost("Add")]
        public async Task<IActionResult> Add(TSchoolsDto entity)
        {
            if (entity == null) { return BadRequest("No Data"); }
            try
            {
                var add = await scheduleServiceManager.SchoolService.Add(entity);
                return Ok(add);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPost("Eidt")]
        public async Task<IActionResult> Eidt(TSchoolsEditDto entity)
        {
            if (entity == null)
            {
                return BadRequest("not found data");
            }
            try
            {
                // entity.ModifiedOn = DateTime.Now;
                var res = await scheduleServiceManager.SchoolService.Update(entity);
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
                var tt = await scheduleServiceManager.SchoolService.GetAll();
                var result = tt.Data.ToList(); // يمكن حذف .AsQueryable() إذا كانت غير ضرورية

                return Ok(await Result<List<TSchoolsDto>>.SuccessAsync(result));
            }
            catch (Exception)
            {

                return StatusCode(500, "حدث خطأ غير متوقع في الخادم.");
            }
        }

        [HttpDelete("Delete")]
        public async Task<IActionResult> Delet(int Id)
        {
            if (Id == 0) { return BadRequest("not delete"); }
            try
            {
                var ff = await scheduleServiceManager.SchoolService.Remove(Id);
                return Ok($"Success delete {Id}");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpGet("GetById")]
        public async Task<IActionResult> GetById(int Id)
        {
            if (Id == 0) { return BadRequest("لايوجد بيانات "); }
            try
            {
                var tt = await scheduleServiceManager.SchoolService.GetById(Id);
                // var result = tt..ToList(); // يمكن حذف .AsQueryable() إذا كانت غير ضرورية
                return Ok(tt);
            }
            catch (Exception)
            {
                return StatusCode(500, "حدث خطأ غير متوقع في الخادم.");
            }
        }
        [HttpPost("Search")]
        public async Task<IActionResult> Search(TSchoolsfilterDto obj)
        {
            try
            {
                // جلب البيانات بالكامل أولاً
                var response = await scheduleServiceManager.SchoolService.GetAll();
                if (response == null || response.Data == null)
                {
                    return Ok(await Result<List<TSchoolsDto>>.SuccessAsync(new List<TSchoolsDto>()));
                }
                var data = response.Data;
                // التحقق مما إذا كان نص البحث فارغاً
                if (string.IsNullOrWhiteSpace(obj.Name))
                {
                    return Ok(await Result<List<TSchoolsDto>>.SuccessAsync(data.ToList()));
                }
                var filteredResult = data
                    .Where(s => s.Name != null && s.Name.Contains(obj.Name, StringComparison.OrdinalIgnoreCase))
                    .ToList();

                return Ok(await Result<List<TSchoolsDto>>.SuccessAsync(filteredResult));
            }
            catch (Exception)
            {

                return StatusCode(500, "حدث خطأ غير متوقع أثناء عملية البحث.");
            }
        }

    }
}

