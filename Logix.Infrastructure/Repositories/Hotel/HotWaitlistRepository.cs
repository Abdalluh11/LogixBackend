using Logix.Domain.Hotel;
using Logix.Application.Interfaces.IRepositories.Hotel;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.Hotel
{
    public class HotWaitlistRepository : GenericRepository<HotWaitlist>, IHotWaitlistRepositroy
    {
        private readonly ApplicationDbContext context;

        public HotWaitlistRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }



    }
}
