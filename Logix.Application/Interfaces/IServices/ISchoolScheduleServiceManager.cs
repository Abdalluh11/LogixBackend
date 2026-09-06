using Logix.Application.Interfaces.IServices.SchoolSchedule;

namespace Logix.Application.Interfaces.IServices
{
    public interface ISchoolScheduleServiceManager
    {
        ITTeacherService TeacherService { get; }
        ITSchoolService SchoolService { get; }
        ITSubjectService SubjectService { get; }
        ITGradeService TGradeService { get; }
        ITTeacherAssignmentService TTeacherAssignmentService { get; }
        ITTimeSlotService TTimeSlotService { get; }
        ITScheduleService TScheduleService { get; }
        ITClassRoomService TClassRoomService { get; }
        ITClassScheduleService TClassScheduleService { get; }
    }
}
