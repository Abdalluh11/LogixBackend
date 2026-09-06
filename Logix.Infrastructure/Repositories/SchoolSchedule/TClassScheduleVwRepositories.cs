//using Logix.Application.Interfaces.IRepositories.SchoolSchedule;
//using Logix.Domain.SchoolSchedule;
//using Logix.Infrastructure.DbContexts;
//using System.Data.Entity;

//namespace Logix.Infrastructure.Repositories.SchoolSchedule
//{
//    public class TClassScheduleVwRepositories : ITClassScheduleVwRepositories
//    {
//        private readonly ApplicationDbContext _context;
//        public TClassScheduleVwRepositories(ApplicationDbContext context)
//        {
//            _context = context;
//        }

//        public IQueryable<TClassScheduleVw> GetEntitiesQuery()
//        {
//            // نستخدم AsNoTracking لسرعة القراءة لأنها View
//            return _context.TClassScheduleVws.AsNoTracking();
//        }
//    }
//}
