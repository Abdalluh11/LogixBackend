using Logix.Domain.Hotel;
using Logix.Application.Interfaces.IRepositories.Hotel;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.Hotel
{
    public class HotVisitReasonRepsoitroy : GenericRepository<HotVisitReason>, IHotVisitReasonRepsoitroy
    {
        private readonly ApplicationDbContext Context;

        public HotVisitReasonRepsoitroy(ApplicationDbContext Context) : base(Context)

        {
            this.Context = Context;
        }


    }
}
