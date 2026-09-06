using Logix.Application.Interfaces.IRepositories.SchoolSchedule;
using Logix.Domain.SchoolSchedule;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.SchoolSchedule
{
    public class TGradeRepository : GenericRepository<TGrade>, ITGradeRepository
    {
        private readonly ApplicationDbContext context;
        public TGradeRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }
    }
}
