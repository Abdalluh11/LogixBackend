using Logix.Domain.ACC;
using Logix.Application.Interfaces.IRepositories.ACC;
using Logix.Infrastructure.DbContexts;


namespace Logix.Infrastructure.Repositories.ACC
{
    public class AccCertificateSettingRepository : GenericRepository<AccCertificateSetting>, IAccCertificateSettingRepository
    {
        private readonly ApplicationDbContext context;

        public AccCertificateSettingRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }
    }
}
