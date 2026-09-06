using Logix.API.Helpers;
using Logix.Application.DTOs.SchoolSchedule;
using Logix.Application.Interfaces.IServices;
using Logix.Domain.SchoolSchedule;
using Logix.Application.Wrapper;
using Microsoft.AspNetCore.Mvc;

namespace Logix.API.Controllers.SchoolSchedule
{
    public class TTeacherAssignmentController : BaseSchoolScheduleApiController
    {
        private readonly ISchoolScheduleServiceManager schoolScheduleManager;
        private readonly IApiDDLHelper apiDDLHelper;
        private readonly ISysConfigurationHelper sysConfigurationHelper;
        public TTeacherAssignmentController(ISchoolScheduleServiceManager schoolScheduleManager, IApiDDLHelper apiDDLHelper, ISysConfigurationHelper sysConfigurationHelper)
        {
            this.schoolScheduleManager = schoolScheduleManager;
            this.apiDDLHelper = apiDDLHelper;
            this.sysConfigurationHelper = sysConfigurationHelper;
        }
        [HttpPost("Add")]
        public async Task<IActionResult> Add(TTeacherAssignmentDto entity)
        {
            if (entity == null) { return BadRequest("No Data"); }
            try
            {
                var add = await schoolScheduleManager.TTeacherAssignmentService.Add(entity);
                return Ok(add);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPost("Eidt")]
        public async Task<IActionResult> Eidt(TTeacherAssignmentEditDto entity)
        {
            if (entity == null)
            {
                return BadRequest("not found data");
            }
            try
            {
                // entity.ModifiedOn = DateTime.Now;
                var res = await schoolScheduleManager.TTeacherAssignmentService.Update(entity);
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
            var result = await schoolScheduleManager.TTeacherAssignmentService.GetAllVW();
            return Ok(result);
        }
        [HttpGet("GetByIdForEdit")]
        public async Task<IActionResult> GetByIdForEdit(int Id)
        {
            if (Id == 0) { return BadRequest("لايوجد بيانات "); }
            try
            {
                var tt = await schoolScheduleManager.TTeacherAssignmentService.GetById(Id);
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
                var ff = await schoolScheduleManager.TTeacherAssignmentService.Remove(Id);
                return Ok($"Success delete {Id}");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPost("Search")]
        public async Task<IActionResult> Search(TTeacherAssignmentVw obj)
        {
            try
            {
                var response = await schoolScheduleManager.TTeacherAssignmentService.GetAllVW();
                if (response == null || response.Data == null)
                {
                    return Ok(await Result<List<TTeacherAssignmentVw>>.SuccessAsync(new List<TTeacherAssignmentVw>()));
                }
                var data = response.Data;

                var filteredResult = data.Where(s =>
                    (string.IsNullOrWhiteSpace(obj.TeacherName) ||
                     (s.TeacherName != null && s.TeacherName.Contains(obj.TeacherName, StringComparison.OrdinalIgnoreCase)))
                    &&
                    (string.IsNullOrWhiteSpace(obj.ClassRoomFullName) ||
                     (s.ClassRoomFullName != null && s.ClassRoomFullName.Contains(obj.ClassRoomFullName, StringComparison.OrdinalIgnoreCase)))
                    &&
                    (string.IsNullOrWhiteSpace(obj.TeacherWithClass) ||
                     (s.TeacherWithClass != null && s.TeacherWithClass.Contains(obj.TeacherWithClass, StringComparison.OrdinalIgnoreCase)))
                ).ToList();

                return Ok(await Result<List<TTeacherAssignmentVw>>.SuccessAsync(filteredResult));
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"حدث خطأ غير متوقع أثناء عملية البحث: {ex.Message}");
            }
        }
    }
}
