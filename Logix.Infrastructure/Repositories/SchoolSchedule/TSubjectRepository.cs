using Logix.Application.Interfaces.IRepositories.SchoolSchedule;
using Logix.Domain.SchoolSchedule;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.SchoolSchedule
{
    public class TSubjectRepository : GenericRepository<TSubject>, ITSubjectRepository
    {
        private readonly ApplicationDbContext context;
        public TSubjectRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }
    }
}
