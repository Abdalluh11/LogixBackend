using Logix.Application.Common;
using Logix.Application.Interfaces.IRepositories.SchoolSchedule;

namespace Logix.Application.Interfaces.IRepositories
{
    public interface ISchoolScheduleRepositoryManager
    {
        ITTeacherRepository TeacherRepository { get; }
        ITSchoolRepository TSchoolRepository { get; }
        ITSubjectRepository TSubjectRepository { get; }
        ITGradeRepository TGradeRepository { get; }
        ITTeacherAssignmentRepository TTeacherAssignmentRepository { get; }
        ITTimeSlotRepository TTimeSlotRepository { get; }
        ITScheduleRepository TScheduleRepository { get; }
        ITClassRoomRepository TClassRoomRepository { get; }
        //ITClassScheduleVwRepositories TClassScheduleVwRepositories { get; }
        //ITTeacherScheduleVwRepositories TTeacherScheduleVwRepositories { get; }

        IUnitOfWork UnitOfWork { get; }
        object TClassScheduleRepository { get; }
    }
}
