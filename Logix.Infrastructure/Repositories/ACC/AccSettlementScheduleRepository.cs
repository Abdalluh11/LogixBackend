using Logix.Domain.ACC;
using Logix.Application.Interfaces.IRepositories.ACC;
using Logix.Infrastructure.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace Logix.Infrastructure.Repositories.ACC
{
    public class AccSettlementScheduleRepository : GenericRepository<AccSettlementSchedule>, IAccSettlementScheduleRepository
    {
        private readonly ApplicationDbContext context;

        public AccSettlementScheduleRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }

        public async Task<IEnumerable<AccSettlementSchedule>> GetAll(AccSettlementSchedule entity)
        {
            return await context.AccSettlementSchedules.ToListAsync();
        }
    }


}
