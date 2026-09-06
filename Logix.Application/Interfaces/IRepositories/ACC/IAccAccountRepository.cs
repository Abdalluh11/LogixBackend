using Logix.Domain.ACC;

namespace Logix.Application.Interfaces.IRepositories.ACC
{

    public interface IAccAccountRepository : IGenericRepository<AccAccount>
    {
        Task<IEnumerable<AccAccountsVw>> GetAllVW();

    }

}
