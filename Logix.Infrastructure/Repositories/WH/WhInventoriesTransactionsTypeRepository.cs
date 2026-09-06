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
    public class WhInventoriesTransactionsTypeRepository : GenericRepository<WhInventoriesTransactionsType>, IWhInventoriesTransactionsTypeRepository
    {
        private readonly ApplicationDbContext context;

        public WhInventoriesTransactionsTypeRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }
    }
}
