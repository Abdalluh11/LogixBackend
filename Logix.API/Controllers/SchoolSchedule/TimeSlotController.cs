using Logix.API.Helpers;
using Logix.Application.DTOs.SchoolSchedule;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Wrapper;
using Microsoft.AspNetCore.Mvc;

namespace Logix.API.Controllers.SchoolSchedule
{
    public class TimeSlotController : BaseSchoolScheduleApiController
    {
        private readonly ISchoolScheduleServiceManager schoolScheduleManager;
        private readonly IApiDDLHelper apiDDLHelper;
        private readonly ISysConfigurationHelper sysConfigurationHelper;
        public TimeSlotController(ISchoolScheduleServiceManager schoolScheduleManager, IApiDDLHelper apiDDLHelper, ISysConfigurationHelper sysConfigurationHelper)
        {
            this.schoolScheduleManager = schoolScheduleManager;
            this.apiDDLHelper = apiDDLHelper;
            this.sysConfigurationHelper = sysConfigurationHelper;
        }
        [HttpPost("Add")]
        public async Task<IActionResult> Add(TTimeSlotDto entity)
        {
            if (entity == null) { return BadRequest("No Data"); }
            try
            {
                var add = await schoolScheduleManager.TTimeSlotService.Add(entity);
                return Ok(add);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPost("Eidt")]
        public async Task<IActionResult> Eidt([FromBody] TTimeSlotEditDto entity)
        {
            if (entity == null)
            {
                return BadRequest("not found data");
            }
            try
            {
                // entity.ModifiedOn = DateTime.Now;
                var res = await schoolScheduleManager.TTimeSlotService.Update(entity);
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
                var tt = await schoolScheduleManager.TTimeSlotService.GetAll();
                var result = tt.Data.ToList(); // يمكن حذف .AsQueryable() إذا كانت غير ضرورية
                return Ok(await Result<List<TTimeSlotDto>>.SuccessAsync(result));
            }
            catch (Exception ex)
            {
                return StatusCode(500, "حدث خطأ غير متوقع في الخادم.");
            }
        }
        [HttpPost("Search")]
        public async Task<IActionResult> Search(TTimeSlotfilterDto obj)
        {
            try
            {
                var response = await schoolScheduleManager.TTimeSlotService.GetAll();
                if (response == null || response.Data == null)
                {
                    return Ok(await Result<List<TTimeSlotDto>>.SuccessAsync(new List<TTimeSlotDto>()));
                }

                var data = response.Data;

                var filteredResult = data
                    .Where(s => !obj.DayOfWeek.HasValue || (s.DayOfWeek.HasValue && s.DayOfWeek == obj.DayOfWeek))
                    .Where(s => !obj.PeriodNumber.HasValue || (s.PeriodNumber.HasValue && s.PeriodNumber == obj.PeriodNumber))
                    .ToList();

                return Ok(await Result<List<TTimeSlotDto>>.SuccessAsync(filteredResult));
            }
            catch (Exception)
            {
                return StatusCode(500, "حدث خطأ غير متوقع أثناء عملية البحث.");
            }
        }
        [HttpGet("GetByIdForEdit")]
        public async Task<IActionResult> GetByIdForEdit(int Id)
        {
            if (Id == 0) { return BadRequest("لايوجد بيانات "); }
            try
            {
                var tt = await schoolScheduleManager.TTimeSlotService.GetById(Id);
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
                var ff = await schoolScheduleManager.TTimeSlotService.Remove(Id);
                return Ok($"Success delete {Id}");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
