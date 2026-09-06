using Logix.Domain.ACC;
using Logix.Application.Interfaces.IRepositories.ACC;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.ACC
{
    public class AccFinancialYearRepository : GenericRepository<AccFinancialYear>, IAccFinancialYearRepository
    {
        public AccFinancialYearRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
