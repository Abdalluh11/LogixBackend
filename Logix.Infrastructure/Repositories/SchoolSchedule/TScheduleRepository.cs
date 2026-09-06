using Logix.Application.Interfaces.IRepositories.SchoolSchedule;
using Logix.Domain.SchoolSchedule;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.SchoolSchedule
{
    public class TScheduleRepository : GenericRepository<TSchedule>, ITScheduleRepository
    {
        private readonly ApplicationDbContext context;
        public TScheduleRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }
    }
}
