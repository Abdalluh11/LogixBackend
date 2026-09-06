using Logix.Application.Interfaces.IRepositories.SchoolSchedule;
using Logix.Domain.SchoolSchedule;
using Logix.Infrastructure.DbContexts;



namespace Logix.Infrastructure.Repositories.SchoolSchedule
{
    public class TTeacherRepository : GenericRepository<TTeacher>, ITTeacherRepository
    {
        private readonly ApplicationDbContext context;
        public TTeacherRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }
        //public async Task<List<TTeacher>> GetAllAsyncWithSchool()
        //{
        //    return await context.TTeachers
        //                         .Include(t => t.School)
        //                         .ToListAsync();
        //}


    }
}
