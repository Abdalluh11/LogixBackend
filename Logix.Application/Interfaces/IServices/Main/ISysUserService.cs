using Logix.Application.DTOs.Main;
using Logix.Application.Wrapper;
using Logix.Domain.Main;

namespace Logix.Application.Interfaces.IServices.Main
{
    public interface ISysUserService : IGenericQueryService<SysUserDto, SysUserVw>, IGenericWriteService<SysUserDto, SysUserEditDto>
    {
        Task<IResult<SysUserLoginTimeDto>> UpdateUserLoginTime(SysUserLoginTimeDto entity, CancellationToken cancellationToken = default);
    }
}
