using Logix.Application.DTOs.Main;
using Logix.Domain.Main;

namespace Logix.Application.Interfaces.IRepositories.Main
{
    public interface ISysDynamicAttributeRepository : IGenericRepository<SysDynamicAttribute>
    {
        Task<SysDynamicAttribute> UpdateUsingProcedure(SysDynamicAttributeEditDto obj);
        Task<SysDynamicAttribute> RemoveUsingProcedure(long id);
    }
}
