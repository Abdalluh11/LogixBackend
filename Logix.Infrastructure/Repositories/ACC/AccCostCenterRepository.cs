using Logix.Domain.ACC;
using Logix.Application.Interfaces.IRepositories.ACC;
using Logix.Infrastructure.DbContexts;
using Microsoft.EntityFrameworkCore;


namespace Logix.Infrastructure.Repositories.ACC
{
    public class AccCostCenterRepository : GenericRepository<AccCostCenter>, IAccCostCenterRepository
    {
        private readonly ApplicationDbContext context;

        public AccCostCenterRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }
        public async Task<IEnumerable<AccCostCenterVws>> GetAllVW()
        {
            return await context.AccCostCenterVws.ToListAsync();
        }
    }
}
