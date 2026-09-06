using Logix.Application.Interfaces.IRepositories.Main;
using Logix.Domain.Main;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.Main
{
    public class SysPackagesPropertyValueRepository : GenericRepository<SysPackagesPropertyValue>, ISysPackagesPropertyValueRepository
    {
        public SysPackagesPropertyValueRepository(ApplicationDbContext context) : base(context)
        {

        }
    }

}
