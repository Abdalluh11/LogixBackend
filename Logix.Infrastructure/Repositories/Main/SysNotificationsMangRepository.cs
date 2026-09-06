using Logix.Application.Interfaces.IRepositories.Main;
using Logix.Domain.Main;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.Main
{
    public class SysNotificationsMangRepository : GenericRepository<SysNotificationsMang>, ISysNotificationsMangRepository
    {
        public SysNotificationsMangRepository(ApplicationDbContext context) : base(context)
        {

        }
    }
}
