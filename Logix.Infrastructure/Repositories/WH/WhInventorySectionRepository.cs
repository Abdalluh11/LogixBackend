using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Logix.Application.Interfaces.IRepositories.WH;
using Logix.Domain.WH;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories
{
    public class WhInventorySectionRepository : GenericRepository<WhInventorySection>, IWhInventorySectionRepository
    {
        private readonly ApplicationDbContext context;

        public WhInventorySectionRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }
    }
}
