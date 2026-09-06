using Logix.Domain.Main;

namespace Logix.Application.Interfaces.IRepositories.Main
{
    public interface ISysPropertyRepository : IGenericRepository<SysProperty>
    {
        Task<SysPropertiesVw> GetByIdVw(long propertyId);
        Task<IEnumerable<SysPropertiesVw>> GetAllVw();
    }
}
