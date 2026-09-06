using Logix.Application.Interfaces.IServices;
using Logix.Application.Interfaces.IServices.SchoolSchedule;

namespace Logix.Application.Services
{
    public class SchoolScheduleServiceManager : ISchoolScheduleServiceManager
    {
        private readonly ITTeacherService teacherService;
        private readonly ITSubjectService subjectService;
        private readonly ITGradeService tGradeService;
        private readonly ITTeacherAssignmentService tTeacherAssignmentService;
        private readonly ITTimeSlotService tTimeSlotService;
        private readonly ITScheduleService tScheduleService;
        private readonly ITClassRoomService classRoomService;
        private readonly ITSchoolService schoolService;
        private readonly ITClassScheduleService classScheduleService;
        public SchoolScheduleServiceManager(
            ITTeacherService teacherService,
            ITSchoolService schoolService,
            ITSubjectService subjectService,
            ITGradeService tGradeService,
            ITTeacherAssignmentService tTeacherAssignmentService,
            ITTimeSlotService tTimeSlotService,
            ITScheduleService tScheduleService,
            ITClassRoomService classRoomService,
            ITClassScheduleService classScheduleService)
        {
            this.teacherService = teacherService;
            this.schoolService = schoolService;
            this.subjectService = subjectService;
            this.tGradeService = tGradeService;
            this.tTeacherAssignmentService = tTeacherAssignmentService;
            this.tTimeSlotService = tTimeSlotService;
            this.tScheduleService = tScheduleService;
            this.classRoomService = classRoomService;
            this.classScheduleService = classScheduleService;
        }
        public ITTeacherService TeacherService => teacherService;
        public ITSchoolService SchoolService => schoolService;
        public ITSubjectService SubjectService => subjectService;
        public ITGradeService TGradeService => tGradeService;
        public ITTeacherAssignmentService TTeacherAssignmentService => tTeacherAssignmentService;
        public ITTimeSlotService TTimeSlotService => tTimeSlotService;
        public ITScheduleService TScheduleService => tScheduleService;
        public ITClassRoomService TClassRoomService => classRoomService;
        public ITClassScheduleService TClassScheduleService => classScheduleService;
    }
}
