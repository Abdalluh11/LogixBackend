using Logix.Application.Interfaces.IRepositories.SchoolSchedule;
using Logix.Domain.SchoolSchedule;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.SchoolSchedule
{
    public class TTimeSlotRepository : GenericRepository<TTimeSlot>, ITTimeSlotRepository
    {
        private readonly ApplicationDbContext context;
        public TTimeSlotRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }
    }
}
