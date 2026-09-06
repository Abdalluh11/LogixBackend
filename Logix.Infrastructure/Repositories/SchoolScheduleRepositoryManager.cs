using Logix.Application.Common;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IRepositories.SchoolSchedule;

namespace Logix.Infrastructure.Repositories
{
    public class SchoolScheduleRepositoryManager : ISchoolScheduleRepositoryManager
    {
        private readonly ITTeacherRepository teacherRepository;
        private readonly ITSchoolRepository schoolRepository;
        private readonly ITSubjectRepository subjectRepository;
        private readonly ITGradeRepository tGradeRepository;
        private readonly ITTeacherAssignmentRepository tTeacherAssignmentRepository;
        private readonly ITTimeSlotRepository tTimeSlotRepository;
        private readonly ITClassRoomRepository tClassRoomRepository;
        private readonly ITScheduleRepository tScheduleRepository;
        //private readonly ITClassScheduleVwRepositories tClassScheduleVw;
        //private readonly ITTeacherScheduleVwRepositories tTeacherScheduleVw;
        private readonly IUnitOfWork unitOfWork;

        public SchoolScheduleRepositoryManager(
            ITTeacherRepository teacherRepository,
            ITSchoolRepository schoolRepository,
            ITSubjectRepository subjectRepository,
            ITGradeRepository tGradeRepository,
            ITTeacherAssignmentRepository tTeacherAssignmentRepository,
            ITTimeSlotRepository tTimeSlotRepository,
            ITScheduleRepository tScheduleRepository,
            ITClassRoomRepository tClassRoomRepository,
        //ITClassScheduleVwRepositories tClassScheduleVw,
        //ITTeacherScheduleVwRepositories tTeacherScheduleVw,
        IUnitOfWork unitOfWork
            )
        {
            this.teacherRepository = teacherRepository;
            this.schoolRepository = schoolRepository;
            this.subjectRepository = subjectRepository;
            this.tGradeRepository = tGradeRepository;
            this.tTeacherAssignmentRepository = tTeacherAssignmentRepository;
            this.tTimeSlotRepository = tTimeSlotRepository;
            this.tScheduleRepository = tScheduleRepository;
            this.tClassRoomRepository = tClassRoomRepository;
            //this.tTeacherScheduleVw = tTeacherScheduleVw;
            //this.tClassScheduleVw = tClassScheduleVw;
            this.unitOfWork = unitOfWork;

        }
        public ITTeacherRepository TeacherRepository => teacherRepository;
        public ITSchoolRepository TSchoolRepository => schoolRepository;
        public ITSubjectRepository TSubjectRepository => subjectRepository;
        public ITGradeRepository TGradeRepository => tGradeRepository;
        public ITTimeSlotRepository TTimeSlotRepository => tTimeSlotRepository;
        public ITScheduleRepository TScheduleRepository => tScheduleRepository;
        public IUnitOfWork UnitOfWork => unitOfWork;
        public ITTeacherAssignmentRepository TTeacherAssignmentRepository => tTeacherAssignmentRepository;
        public ITClassRoomRepository TClassRoomRepository => tClassRoomRepository;

        public object TClassScheduleRepository => throw new NotImplementedException();

        //public ITClassScheduleVwRepositories TClassScheduleVwRepositories => tClassScheduleVw;

        //public ITTeacherScheduleVwRepositories TTeacherScheduleVwRepositories => tTeacherScheduleVw;

        //public object TClassScheduleRepository => throw new NotImplementedException();
    }
}
