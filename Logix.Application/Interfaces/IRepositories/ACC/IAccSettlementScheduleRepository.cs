using Logix.Domain.ACC;

namespace Logix.Application.Interfaces.IRepositories.ACC
{
    public interface IAccSettlementScheduleRepository : IGenericRepository<AccSettlementSchedule>
    {
        Task<IEnumerable<AccSettlementSchedule>> GetAll(AccSettlementSchedule entity);
        //Task<AccSettlementSchedule> Add(AccSettlementSchedule entity);



    }
}
