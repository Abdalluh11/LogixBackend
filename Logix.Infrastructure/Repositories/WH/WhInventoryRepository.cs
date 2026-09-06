using Logix.Application.Interfaces.IRepositories.WH;
using Logix.Domain.WH;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.WH
{
    public class WhInventoryRepository : GenericRepository<WhInventory>, IWhInventoryRepository
    {
        private readonly ApplicationDbContext context;

        public WhInventoryRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }
    }
}
