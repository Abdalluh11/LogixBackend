using Logix.Domain.Hotel;
using Logix.Application.Interfaces.IRepositories.Hotel;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.Hotel
{
    public class HotWelcomeKitRepository : GenericRepository<HotWelcomeKit>, IHotWelcomeKitRepository
    {
        private readonly ApplicationDbContext context;

        public HotWelcomeKitRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;

        }




    }
}
