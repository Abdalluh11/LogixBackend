//using Logix.Application.Interfaces.IRepositories.SchoolSchedule;
//using Logix.Domain.SchoolSchedule;
//using Logix.Infrastructure.DbContexts;
//using System.Data.Entity;

//namespace Logix.Infrastructure.Repositories.SchoolSchedule
//{
//    public class TTeacherScheduleVwRepositories : ITTeacherScheduleVwRepositories
//    {
//        private readonly ApplicationDbContext _context;
//        public TTeacherScheduleVwRepositories(ApplicationDbContext context)
//        {
//            _context = context;
//        }

//        public IQueryable<TTeacherScheduleVw> GetEntitiesQuery()
//        {
//            return _context.TTeacherScheduleVws.AsNoTracking();
//        }
//    }
//}
