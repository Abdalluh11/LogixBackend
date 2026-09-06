using Logix.Application.Interfaces.IRepositories.ACC;
using Logix.Domain.ACC;
using Logix.Infrastructure.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace Logix.Infrastructure.Repositories.ACC
{
    public class AccAccountRepository : GenericRepository<AccAccount>, IAccAccountRepository
    {
        private readonly ApplicationDbContext context;

        public AccAccountRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }
        public async Task<IEnumerable<AccAccountsVw>> GetAllVW()
        {
            return await context.AccAccountsVw.ToListAsync();
        }


    }
}
