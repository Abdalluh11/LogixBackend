using Logix.API.Helpers;
using Logix.Application.DTOs.SchoolSchedule;
using Logix.Application.Interfaces.IServices;
using Logix.Domain.SchoolSchedule;
using Logix.Application.Wrapper;
using Microsoft.AspNetCore.Mvc;

namespace Logix.API.Controllers.SchoolSchedule
{
    public class GradeController : BaseSchoolScheduleApiController
    {
        private readonly ISchoolScheduleServiceManager schoolScheduleManager;
        private readonly IApiDDLHelper apiDDLHelper;
        private readonly ISysConfigurationHelper sysConfigurationHelper;
        public GradeController(ISchoolScheduleServiceManager schoolScheduleManager, IApiDDLHelper apiDDLHelper, ISysConfigurationHelper sysConfigurationHelper)
        {
            this.schoolScheduleManager = schoolScheduleManager;
            this.apiDDLHelper = apiDDLHelper;
            this.sysConfigurationHelper = sysConfigurationHelper;
        }
        [HttpPost("Add")]
        public async Task<IActionResult> Add(TGradesDto entity)
        {
            if (entity == null) { return BadRequest("No Data"); }
            try
            {
                var add = await schoolScheduleManager.TGradeService.Add(entity);
                return Ok(add);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPost("Eidt")]
        public async Task<IActionResult> Eidt(TGradeEditDto entity)
        {
            if (entity == null)
            {
                return BadRequest("not found data");
            }
            try
            {
                var res = await schoolScheduleManager.TGradeService.Update(entity);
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
            var result = await schoolScheduleManager.TGradeService.GetAll();
            return Ok(result);
        }
        [HttpGet("GetByIdForEdit")]
        public async Task<IActionResult> GetById(int Id)
        {
            if (Id == 0) { return BadRequest("لايوجد بيانات "); }
            try
            {
                var tt = await schoolScheduleManager.TGradeService.GetById(Id);
                return Ok(tt);
            }
            catch (Exception)
            {
                return StatusCode(500, "حدث خطأ غير متوقع في الخادم.");
            }
        }
        [HttpPost("Search")]
        public async Task<IActionResult> Search([FromBody] TGradeVw? obj)
        {
            try
            {
                var response = await schoolScheduleManager.TGradeService.GetAllVW();

                var data = response?.Data ?? new List<TGradeVw>();


                if (obj == null || string.IsNullOrWhiteSpace(obj.Name))
                {
                    return Ok(await Result<List<TGradeVw>>.SuccessAsync(data.ToList()));
                }

                var filteredResult = data
                    .Where(s => s.Name != null &&
                                s.Name.Contains(obj.Name, StringComparison.OrdinalIgnoreCase))
                    .ToList();

                return Ok(await Result<List<TGradeVw>>.SuccessAsync(filteredResult));
            }
            catch (Exception)
            {
                return StatusCode(500, "حدث خطأ غير متوقع أثناء عملية البحث.");
            }
        }


        [HttpDelete("Delete")]
        public async Task<IActionResult> Delet(int Id)
        {
            if (Id == 0) { return BadRequest("not delet"); }
            try
            {
                var ff = await schoolScheduleManager.TGradeService.Remove(Id);
                return Ok($"Success delete {Id}");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}