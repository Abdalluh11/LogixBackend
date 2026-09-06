using Logix.Domain.ACC;
using Logix.Application.Interfaces.IRepositories.ACC;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.ACC
{
    public class AccPeriodsRepository : GenericRepository<AccPeriod>, IAccPeriodsRepository
    {
        public AccPeriodsRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
