using Logix.Application.Interfaces.IRepositories.SchoolSchedule;
using Logix.Domain.SchoolSchedule;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.SchoolSchedule
{
    public class TClassRoomRepository : GenericRepository<TClassRoom>, ITClassRoomRepository
    {
        private readonly ApplicationDbContext context;
        public TClassRoomRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }
    }
}
