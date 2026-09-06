using Logix.Domain.ACC;
using Logix.Application.Interfaces.IRepositories.ACC;
using Logix.Infrastructure.DbContexts;


namespace Logix.Infrastructure.Repositories.ACC
{
    public class AccJournalMasterStatusRepository : GenericRepository<AccJournalMasterStatus>, IAccJournalMasterStatusRepository
    {
        private readonly ApplicationDbContext context;

        public AccJournalMasterStatusRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }
    }
}
