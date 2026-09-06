using Logix.Domain.Hotel;
using Logix.Application.Interfaces.IRepositories.Hotel;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.Hotel
{
    public class HotWelcomeKitItemRepository : GenericRepository<HotWelcomeKitItem>, IHotWelcomeKitItemRepository
    {
        private readonly ApplicationDbContext context;

        public HotWelcomeKitItemRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;

        }


    }
}
