using Logix.Domain.ACC;
using Logix.Application.DTOs.Main;
using Logix.Application.Interfaces.IRepositories.Main;
using Logix.Domain.Main;
using Logix.Infrastructure.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace Logix.Infrastructure.Repositories.Main
{
    public class SysSystemRepository : GenericRepository<SysSystem>, ISysSystemRepository
    {
        private readonly ApplicationDbContext context;

        public SysSystemRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }

        public async Task<IEnumerable<MainListDto>> GetMainList(long userId, int sysId, int cmdType)
        {
            var r = context.Set<MainListDto>().FromSqlRaw($"exec SYS_USER_SP @cmdType={cmdType}, @User_id={userId}, @system_id={sysId}").AsEnumerable().ToList();

            return r;

        }


        public async Task<IEnumerable<ScreenSearchDto>> SearchScreen(string name, int groupId, int language)
        {
            /*var r1 = context.Database.ExecuteSqlRaw("select (case when {0}=1 then  SCREEN_NAME else SCREEN_NAME2 end) as SCREEN_NAME,SCREEN_NAME2,SCREEN_ID,Folder,SCREEN_URL, URL,Sys_Screen.IsCore  from Sys_Screen,Sys_System where Sys_System.System_Id=Sys_Screen.System_Id and Sys_System.ISDEL=0 and (SCREEN_NAME like N'%'+{1}+'%' or SCREEN_NAME2 like N'%'+{1}+'%') and Sys_Screen.isdel=0 and Sys_SCREEN.SCREEN_ID in (select SCREEN_ID from sys_screen_installed where isdeleted=0) and SCREEN_URL<>'#' and SCREEN_ID in (select SCREEN_ID from Sys_SCREEN_PERMISSION where GroupID = {2} and SCREEN_SHOW = 1)", language, name, groupId);
             var r = context.Set<ScreenSearchDto>().FromSqlRaw("select (case when {0}=1 then  SCREEN_NAME else SCREEN_NAME2 end) as SCREEN_NAME,SCREEN_NAME2,SCREEN_ID,Folder,SCREEN_URL, URL,Sys_Screen.IsCore  from Sys_Screen,Sys_System where Sys_System.System_Id=Sys_Screen.System_Id and Sys_System.ISDEL=0 and (SCREEN_NAME like N'%'+{1}+'%' or SCREEN_NAME2 like N'%'+{1}+'%') and Sys_Screen.isdel=0 and Sys_SCREEN.SCREEN_ID in (select SCREEN_ID from sys_screen_installed where isdeleted=0) and SCREEN_URL<>'#' and SCREEN_ID in (select SCREEN_ID from Sys_SCREEN_PERMISSION where GroupID = {2} and SCREEN_SHOW = 1)",language, name, groupId)
             .AsEnumerable().Select(s=> new ScreenSearchDto {
             Folder = s.Folder,
             IsCore = s.IsCore,
             SCREEN_ID = s.SCREEN_ID,
             SCREEN_NAME = s.SCREEN_NAME,
             SCREEN_NAME2 = s.SCREEN_NAME2,
             SCREEN_URL = s.SCREEN_URL,
             URL = s.URL,
             }).ToList();

             return r;*/

            var result = context.SysScreens
    .Join(context.SysSystems,
        screen => screen.SystemId,
        system => system.SystemId,
        (screen, system) => new { Screen = screen, System = system })
    .Where(joinResult => joinResult.System.Isdel == false &&
        (joinResult.Screen.ScreenName.Contains(name) || joinResult.Screen.ScreenName2.Contains(name)) &&
        joinResult.Screen.Isdel == false &&
        context.SysScreenInstalleds
            .Where(installed => installed.IsDeleted == false)
            .Select(installed => installed.ScreenId)
            .Contains(joinResult.Screen.ScreenId) &&
        joinResult.Screen.ScreenUrl != "#" &&
        context.SysScreenPermissions
            .Where(permission => permission.GroupId == groupId && permission.ScreenShow == true)
            .Select(permission => permission.ScreenId)
            .Contains(joinResult.Screen.ScreenId))
    .Select(joinResult => new ScreenSearchDto
    {
        ScreenName = language == 1 ? joinResult.Screen.ScreenName : joinResult.Screen.ScreenName2,
        ScreenName2 = joinResult.Screen.ScreenName2,
        ScreenId = joinResult.Screen.ScreenId,
        Folder = joinResult.System.Folder,
        ScreenUrl = joinResult.Screen.ScreenUrl,
        Url = joinResult.Screen.Url,
        IsCore = joinResult.Screen.IsCore
    })
    .ToList();


            return result;

        }

        public async Task<IEnumerable<SubListDto>> GetSubList(long userId, int sysId, int cmdType, int parent)
        {

            var r = context.Set<SubListDto>().FromSqlRaw($"exec SYS_USER_SP @cmdType={cmdType}, @User_id={userId}, @system_id={sysId}, @parent_id={parent}").AsEnumerable().ToList();

            return r;

        }

        public async Task<IEnumerable<SysBranchVw>> GetSysBranchVw()
        {
            return await context.SysBranchVws.ToListAsync();
        }

        public async Task<IEnumerable<AccFacilitiesVw>> GetFacilities()
        {
            return await context.AccFacilitiesVws.ToListAsync();
        }

        public async Task<IEnumerable<AccFinancialYear>> GetFinancialYears(long facilityId)
        {
            return await context.AccFinancialYears.Where(f => f.FacilityId == facilityId).ToListAsync();
        }

        public async Task<IEnumerable<AccFinancialYear>> GetFinancialYears()
        {
            return await context.AccFinancialYears.ToListAsync();
        }
        public async Task<IEnumerable<SysTasksVw>> GetTasksByUser(long userId)
        {
            DateTime curDate = DateTime.Now; // Assuming you have the current date value

            var tasks = await context.SysTasksVws
                .Where(t => t.StatusId != 4 && t.StatusId != 5 && t.StatusId != 6
                    && t.AssigneeToUserId != null
                    && t.Isdel == false)

                .OrderBy(t => t.Priority)
                .ToListAsync();

            return tasks;
        }

        /* public async Task<IEnumerable<string>> GetSysUsers<T>()
         {
             var res =  context.SysLookupData.FromSqlRaw("Select * from dbo.Sys_User");    
             return res.ToList<T>();
         }*/
    }
}
