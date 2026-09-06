using Logix.Domain.ACC;
using Logix.Application.Interfaces.IRepositories.ACC;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.ACC
{
    public class AccReceivablesPayablesTransactionRepository : GenericRepository<AccReceivablesPayablesTransaction>, IAccReceivablesPayablesTransactionRepository
    {
        private readonly ApplicationDbContext context;

        public AccReceivablesPayablesTransactionRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }


    }


}
