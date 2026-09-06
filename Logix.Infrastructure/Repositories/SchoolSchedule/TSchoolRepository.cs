using Logix.Application.Interfaces.IRepositories.SchoolSchedule;
using Logix.Domain.SchoolSchedule;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.SchoolSchedule
{
    public class TSchoolRepository : GenericRepository<TSchool>, ITSchoolRepository
    {
        private readonly ApplicationDbContext context;
        public TSchoolRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }
    }
}
