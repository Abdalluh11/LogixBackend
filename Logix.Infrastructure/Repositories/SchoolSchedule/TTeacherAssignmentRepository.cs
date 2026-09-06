using Logix.Application.Interfaces.IRepositories.SchoolSchedule;
using Logix.Domain.SchoolSchedule;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.SchoolSchedule
{
    public class TTeacherAssignmentRepository : GenericRepository<TTeacherAssignment>, ITTeacherAssignmentRepository
    {
        private readonly ApplicationDbContext context;
        public TTeacherAssignmentRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }
    }
}
