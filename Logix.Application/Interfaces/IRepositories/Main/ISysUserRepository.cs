using Logix.Application.DTOs.Main;
using Logix.Application.Wrapper;
using Logix.Domain.Main;
using System.Linq.Expressions;

namespace Logix.Application.Interfaces.IRepositories.Main
{
    public interface ISysUserRepository : IGenericRepository<SysUser>
    {
        Task<SysUserVw> Login(string username, string password, long facilityId);
        Task<IEnumerable<SysUserVw>> GetUsersByEmpId(int empId, long userId);
        Task<IEnumerable<SysUserVw>> GetAllFromView(Expression<Func<SysUserVw, bool>> expression);
        Task<bool> DisableUserByEmpID(int empId);
        Task<string> GetDecryptPassword(long id);
        Task<string> AddByProcedure(SysUserDto obj);
        Task<string> EditByProcedure(SysUserEditDto obj);
    }
}
