using Logix.Domain.ACC;
using Logix.Application.Interfaces.IRepositories.ACC;
using Logix.Infrastructure.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace Logix.Infrastructure.Repositories.ACC
{
    public class AccReconciliationRepository : GenericRepository<AccReconciliation>, IAccReconciliationRepository
    {
        private readonly ApplicationDbContext context;

        public AccReconciliationRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }

        public async Task<IEnumerable<AccReconciliation>> GetAll(AccReconciliation entity)
        {
            return await context.AccReconciliations.ToListAsync();
        }
    }
}
