using Logix.Application.DTOs.ACC;
using Logix.Application.DTOs.Main;
using Logix.Domain.ACC;
using Logix.Domain.Main;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logix.Application.Interfaces.IRepositories.Main
{
    public interface ISysSystemRepository : IGenericRepository<SysSystem>
    {
        Task<IEnumerable<MainListDto>> GetMainList(long userId, int sysId, int cmdType);
        Task<IEnumerable<SubListDto>> GetSubList(long userId, int sysId, int cmdType, int parent);
        Task<IEnumerable<SysBranchVw>> GetSysBranchVw();
        Task<IEnumerable<AccFacilitiesVw>> GetFacilities();
        Task<IEnumerable<AccFinancialYear>> GetFinancialYears(long facilityId);
        Task<IEnumerable<AccFinancialYear>> GetFinancialYears();

        Task<IEnumerable<ScreenSearchDto>> SearchScreen(string name, int groupId, int language);
        Task<IEnumerable<SysTasksVw>> GetTasksByUser(long userId);
    }
}
