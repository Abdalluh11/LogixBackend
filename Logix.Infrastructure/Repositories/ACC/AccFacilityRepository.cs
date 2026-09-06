using Logix.Domain.ACC;
using Logix.Application.Interfaces.IRepositories.ACC;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.ACC
{
    public class AccFacilityRepository : GenericRepository<AccFacility>, IAccFacilityRepository
    {
        //private readonly ApplicationDbContext context;

        public AccFacilityRepository(ApplicationDbContext context) : base(context)
        {
            //this.context = context;
        }

        //public async Task<IEnumerable<AccFacilitiesVw>> GetAllVW()
        //{
        //    return await context.AccFacilitiesVws.ToListAsync();
        //}
    }
}
