using Logix.Application.DTOs.ACC;
using Logix.Application.DTOs.Main;
using Logix.Application.Wrapper;
using Logix.Domain.ACC;
using Logix.Domain.Main;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Logix.Application.Interfaces.IServices.Main
{
    public interface ISysSystemService : IGenericQueryService<SysSystemDto, SysSystem>
    {
        Task<IResult<SysSystemDto>> Add(SysSystemDto entity, CancellationToken cancellationToken = default);
       
        Task<IResult> Remove(int Id, CancellationToken cancellationToken = default);
        Task<IResult<SysSystemDto>> Update(SysSystemDto entity, CancellationToken cancellationToken = default);
        Task<IResult> ChangeActive(SysSystemDto entity, CancellationToken cancellationToken = default);

        Task<IResult<IEnumerable<MainListDto>>> GetMainList(long userId, int sysId, int cmdType);
        Task<IResult<IEnumerable<SubListDto>>> GetSubList(long userId, int sysId, int cmdType, int parent);
        Task<IResult<IEnumerable<SysBranchVw>>> GetSysBranchVw();
        Task<IResult<IEnumerable<AccFacilitiesVw>>> GetFacilities();
        Task<IResult<IEnumerable<AccFinancialYear>>> GetFinancialYears(long facilityId);
        Task<IResult<IEnumerable<AccFinancialYear>>> GetFinancialYears();

        Task<IResult<IEnumerable<ScreenSearchDto>>> SearchScreens(string name);
        Task<IResult<IEnumerable<SysTasksVwDto>>> GetTasksByUser(long userId);
    }
}
