using Logix.API.Helpers;
using Logix.Application.Common;
using Logix.Application.DTOs.Main;
using Logix.Application.Interfaces.IServices;
using Logix.Domain.Main;
using Logix.Domain.SchoolSchedule;
using Logix.Application.Wrapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Result = Logix.Application.Wrapper.Result;

namespace Logix.API.Controllers
{
    [Route($"api/{ApiConfig.ApiVersion}/[controller]")]
    [ApiController]
    public class DDLApiController : ControllerBase
    {
        private readonly IApiDDLHelper ddlHelper;
        private readonly ILocalizationService localization;
        private readonly ISessionHelper session;
        private readonly ISysConfigurationHelper configHelper;
        private readonly IMainServiceManager mainServiceManager;
        private readonly IDDListHelper listHelper;
        private readonly IPermissionHelper permission;
        public DDLApiController(IApiDDLHelper ddlHelper, ISessionHelper session, ISysConfigurationHelper configHelper, IMainServiceManager mainServiceManager, IDDListHelper listHelper, ILocalizationService localization, IPermissionHelper permission)
        {
            this.ddlHelper = ddlHelper;
            this.session = session;
            this.configHelper = configHelper;
            this.mainServiceManager = mainServiceManager;
            this.listHelper = listHelper;
            this.localization = localization;
            this.permission = permission;
        }
        #region ========== Drop down list From main tables (Sys) =========

        [HttpGet("DDLSystems")]
        public async Task<IActionResult> DDLSystems()
        {
            try
            {
                var list = new SelectList(new List<DDListItem<SysSystemDto>>());
                list = await ddlHelper.GetAnyLis<SysSystem, long>(s => s.Isdel == false, "SystemId", (session.Language == 1) ? "SystemName" : "SystemName2");
                return Ok(await Result<SelectList>.SuccessAsync(list));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }

        [HttpGet("DDLScreens")]
        public async Task<IActionResult> DDLScreens()
        {
            try
            {
                var list = new SelectList(new List<DDListItem<SysScreen>>());
                var systemsIds = await mainServiceManager.SysSystemService.GetAll(s => s.SystemId, s => s.Isdel == false);
                if (systemsIds.Succeeded)
                {
                    List<int> systemsIdsArr = new();
                    foreach (var item in systemsIds.Data)
                    {
                        systemsIdsArr.Add(item);
                    }
                    list = await ddlHelper.GetAnyLis<SysScreen, long>(s => s.Isdel == false && systemsIdsArr.Contains(s.SystemId ?? 0), "ScreenId", (session.Language == 1) ? "ScreenName" : "ScreenName2");
                }

                return Ok(await Result<SelectList>.SuccessAsync(list));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }

        [HttpGet("DDLSystemScreens")]
        public async Task<IActionResult> DDLSystemScreens(int systemId)
        {
            try
            {
                if (systemId > 0)
                {
                    var list = new SelectList(new List<DDListItem<SysScreen>>());
                    list = await ddlHelper.GetAnyLis<SysScreen, long>(s => s.SystemId == systemId && s.ParentId != s.ScreenId && s.Isdel == false, "ScreenId", (session.Language == 1) ? "ScreenName" : "ScreenName2");
                    return Ok(await Result<SelectList>.SuccessAsync(list));
                }

                return Ok(await Result.FailAsync("Invalid System Id"));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }


        [HttpGet("DDLParentScreens")]
        public async Task<IActionResult> DDLParentScreens(int systemId)
        {
            try
            {
                if (systemId > 0)
                {
                    var list = new SelectList(new List<DDListItem<SysScreen>>());
                    list = await ddlHelper.GetAnyLis<SysScreen, long>(s => s.SystemId == systemId && s.ParentId == s.ScreenId && s.Isdel == false, "ScreenId", (session.Language == 1) ? "ScreenName" : "ScreenName2");
                    return Ok(await Result<SelectList>.SuccessAsync(list));
                }

                return Ok(await Result.FailAsync("Invalid System Id"));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }

        [HttpGet("DDLChildScreens")]
        public async Task<IActionResult> DDLChildScreens(long parentId)
        {
            try
            {
                if (parentId > 0)
                {
                    var list = new SelectList(new List<DDListItem<SysScreen>>());
                    list = await ddlHelper.GetAnyLis<SysScreen, long>(s => s.ParentId != s.ScreenId && s.ParentId == parentId && s.Isdel == false, "ScreenId", (session.Language == 1) ? "ScreenName" : "ScreenName2");
                    return Ok(await Result<SelectList>.SuccessAsync(list));
                }

                return Ok(await Result.FailAsync("Invalid System Id"));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }

        [HttpGet("DDLMainCategoriesBySysId")]
        public async Task<IActionResult> DDLMainCategoriesBySysId(string systemId)
        {
            try
            {
                if (systemId != "0")
                {
                    var list = new SelectList(new List<DDListItem<SysLookupCategory>>());
                    list = await ddlHelper.GetAnyLis<SysLookupCategory, long>(s => s.SystemId == systemId && s.Isdel == false, "CatagoriesId", (session.Language == 1) ? "CatagoriesName" : "CatagoriesName2");
                    return Ok(await Result<SelectList>.SuccessAsync(list));
                }

                return Ok(await Result.FailAsync("Invalid System Id"));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }

        [HttpGet("DDLLookupCatagories")]
        public async Task<IActionResult> DDLLookupCatagories()
        {
            try
            {
                var list = new SelectList(new List<DDListItem<SysLookupCategory>>());
                list = await ddlHelper.GetAnyLis<SysLookupCategory, long>(s => s.Isdel == false, "CatagoriesId", (session.Language == 1) ? "CatagoriesName" : "CatagoriesName2");
                return Ok(await Result<SelectList>.SuccessAsync(list));

            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }



        [HttpGet("DDLCurrency")]
        public async Task<IActionResult> DDLCurrency()
        {
            var lang = session.Language;

            try
            {
                var list = new SelectList(new List<DDListItem<SysCurrencyDto>>());
                list = await ddlHelper.GetAnyLis<SysCurrency, int>(d => d.IsDeleted == false, "Id", lang == 1 ? "Name" : "Name2");
                return Ok(await Result<SelectList>.SuccessAsync(list));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }

        [HttpGet("DDLAnnouncementLocations")]
        public async Task<IActionResult> DDLAnnouncementLocations()
        {
            try
            {
                var list = new SelectList(new List<DDListItem<SysAnnouncementLocationVw>>());
                list = await ddlHelper.GetAnyLis<SysAnnouncementLocationVw, long>(s => s.Isdel == false, "Id", "LocationName");
                return Ok(await Result<SelectList>.SuccessAsync(list));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }

        [HttpGet("DDLSysTables")]
        public async Task<IActionResult> DDLSysTables()
        {
            try
            {
                var list = new SelectList(new List<DDListItem<SysTable>>());
                list = await ddlHelper.GetAnyLis<SysTable, int>("TableId", "TableDescription");
                return Ok(await Result<SelectList>.SuccessAsync(list));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }

        [HttpGet("DDLSysTableFields")]
        public async Task<IActionResult> DDLSysTableFields(long tableId)
        {
            try
            {
                var list = new SelectList(new List<DDListItem<SysTableField>>());
                list = await ddlHelper.GetAnyLis<SysTableField, long>(f => f.TableId == tableId, "Id", session.Language == 1 ? "Desc1" : "Desc2");
                return Ok(await Result<SelectList>.SuccessAsync(list));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }

        [HttpGet("DDLDynamicAttributeDataType")]
        public async Task<IActionResult> DDLDynamicAttributeDataType()
        {
            try
            {
                var list = new SelectList(new List<DDListItem<SysDynamicAttributeDataType>>());
                list = await ddlHelper.GetAnyLis<SysDynamicAttributeDataType, int>("Id", (session.Language == 1) ? "DataTypeCaption" : "DataTypeName");
                return Ok(await Result<SelectList>.SuccessAsync(list));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }

        [HttpGet("DDLUsers")]
        public async Task<IActionResult> DDLUsers(long tableId)
        {
            try
            {
                var list = new SelectList(new List<DDListItem<SysUser>>());
                list = await ddlHelper.GetAnyLis<SysUser, long>(u => u.IsDeleted == false && u.Enable == 1
                && u.FacilityId == session.FacilityId, "Id", "UserFullname");

                return Ok(await Result<SelectList>.SuccessAsync(list));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }

        [HttpGet("DDLUserType")]
        public async Task<IActionResult> DDLUserType()
        {
            try
            {
                var list = new SelectList(new List<DDListItem<SysUserTypeDto>>());
                list = await ddlHelper.GetAnyLis<SysUserType, int>("UserTypeId", "UserTypeName");
                return Ok(await Result<SelectList>.SuccessAsync(list));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }

        [HttpGet("DDLUserType2")]
        public async Task<IActionResult> DDLUserType2()
        {
            try
            {
                var list = await ddlHelper.GetAnyLis<SysUserType2, int>("Id", session.Language == 1 ? "Name" : "Name2");
                return Ok(await Result<SelectList>.SuccessAsync(list));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }

        [HttpGet("DDLActivityType")]
        public async Task<IActionResult> DDLActivityType()
        {
            try
            {
                // var list = new SelectList(new List<DDListItem<SysActivityType>>());
                var list = await ddlHelper.GetAnyLis<SysActivityType, int>("ActivityTypeID", "ActivityType");
                return Ok(await Result<SelectList>.SuccessAsync(list));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }

        [HttpGet("DDLSysGroup")]
        public async Task<IActionResult> DDLSysGroup(int lang = 1)
        {
            try
            {
                var list = await ddlHelper.GetAnyLis<SysGroup, int>(b => b.Isdel == false && b.FacilityId == session.FacilityId, "GroupId", "GroupName");
                return Ok(await Result<SelectList>.SuccessAsync(list));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }

        [HttpGet("DDLInvestBranches")]
        public async Task<IActionResult> DDLInvestBranches(int lang = 1)
        {
            try
            {
                var branchs = session.Branches.Split(',');
                var list = await ddlHelper.GetAnyLis<InvestBranch, int>(b => b.Isdel == false && b.FacilityId == session.FacilityId && branchs.Contains(b.BranchId.ToString()), "BranchId", lang == 1 ? "BraName" : "BraName2");
                return Ok(await Result<SelectList>.SuccessAsync(list));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }

        [HttpGet("DDLBranchesByFacilityId")]
        public async Task<IActionResult> DDLBranchesByFacilityId(long facilityId)
        {
            try
            {
                if (facilityId > 0)
                {
                    var list = await ddlHelper.GetAnyLis<InvestBranch, int>(s => s.FacilityId == facilityId && s.Isdel == false, "BranchId", (session.Language == 1) ? "BraName" : "BraName2");
                    return Ok(await Result<SelectList>.SuccessAsync(list));
                }

                return Ok(await Result.FailAsync("Invalid facility Id"));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        #endregion ========== End lists From main tables (Sys)

        [HttpGet("DDLEmployees")]
        public async Task<IActionResult> DDLEmployees(long tableId)
        {
            try
            {
                var list = new SelectList(new List<DDListItem<SysUser>>());
                var branchesId = session.Branches.Split(',');

                list = await ddlHelper.GetAnyLis<SysUser, long>(u => u.IsDeleted == false && u.Enable == 1 && u.UserTypeId == 1
                && u.FacilityId == session.FacilityId && branchesId.Contains(u.UserPkId.ToString()),
                "Id", "UserFullname");

                return Ok(await Result<SelectList>.SuccessAsync(list));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }

        [HttpGet("GetDDLCatalog")]
        public async Task<IActionResult> GetDDLCatalog()
        {
            try
            {
                var getList = await mainServiceManager.SysLookupCategoryService.GetAll(d => d.Isdel == false);
                if (getList.Succeeded && getList.Data != null)
                {
                    var list = getList.Data.Select(s => new { Id = s.CatagoriesId, Name1 = s.CatagoriesName, Name2 = s.CatagoriesName2 });
                    return Ok(await Result<object>.SuccessAsync(list, "قائمة بجميع القوائم المنسدلة  بالنظام"));
                }

                return Ok(await Result<SysLookupCategoryDto>.SuccessAsync(getList.Status.message));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }

        [HttpGet("GetDDLByCategoryId")]
        public async Task<IActionResult> DDLJobCategories(int id, int lang = 1)
        {
            try
            {
                var list = await ddlHelper.GetByCategoryId(id, lang);
                return Ok(await Result<SelectList>.SuccessAsync(list));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }

        //[HttpGet("GetDDLByHolday")]
        //public async Task<IActionResult> GetDDLByHolday ()
        //{
        //    try
        //    {
        //        var selectList= hr
        //        int lang = session.Language;
        //        var list = await ddlHelper.GetAnyLis<HrHoliday, long>(b => b.IsDeleted == false, "HoldayID","Holdayname");
        //        return Ok(await Result<SelectList>.SuccessAsync(list));
        //    }
        //    catch { return Ok(await Result.FailAsync("faild get select Holday")); }
        //}




        [HttpGet("DDLCities")]
        public async Task<IActionResult> DDLCities()
        {
            try
            {
                int lang = session.Language;
                var list = await ddlHelper.GetAnyLis<SysCites, int>(b => b.IsDeleted == false, "CityID", lang == 2 ? "CityName2" : "CityName");
                return Ok(await Result<SelectList>.SuccessAsync(list));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }

        [HttpGet("DDLDepartmentCategories")]
        public async Task<IActionResult> DDLDepartmentCategories(int lang = 1)
        {
            try
            {
                var list = await ddlHelper.GetAnyLis<SysDepartmentCatagory, int>("Id", lang == 2 ? "CatName" : "CatName");
                return Ok(await Result<SelectList>.SuccessAsync(list));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }

        [HttpGet("DDLDepartmentsParent")]
        public async Task<IActionResult> DDLDepartmentsParent(int lang = 1)
        {
            try
            {
                var list = await ddlHelper.GetAnyLis<SysDepartment, int>(d => d.FacilityId == session.FacilityId && d.IsDeleted == false && d.Id != d.ParentId, "Id", lang == 2 ? "Name" : "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        /*
                [HttpGet("DDLDepartments")]
                public async Task<IActionResult> DDLDepartments(int lang = 1)
                {
                    try
                    {
                        var list = await ddlHelper.GetAnyLis<SysDepartment, int>(d => d.TypeId == 1 && d.IsDeleted == false && d.StatusId == 1, "Id", lang == 2 ? "CatName" : "CatName");
                        return Ok(list);
                    }
                    catch (Exception ex)
                    {
                        return BadRequest(ex.Message);
                    }
                }
        */


        [HttpGet("DDLBranches")]
        public async Task<IActionResult> DDLBranches(int lang = 1)
        {
            try
            {
                var list = await ddlHelper.GetAnyLis<SysBranchVw, int>(b => b.Isdel == false && b.FacilityId == session.FacilityId, "BranchId", lang == 2 ? "BraName2" : "BraName");
                return Ok(await Result<SelectList>.SuccessAsync(list));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }

        [HttpGet("DDLGrades")]
        public async Task<IActionResult> DDLGrades(int lang = 1)
        {
            try
            {
                var list = await ddlHelper.GetAnyLis<TGradeVw, int>("Id", lang == 2 ? "Name" : "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }

        [HttpGet("DDLTeachers")]
        public async Task<IActionResult> DDLTeachers(int lang = 1)
        {
            try
            {
                var list = await ddlHelper.GetAnyLis<TTecherVw, int>("Id", lang == 2 ? "FullInfo" : "FullInfo");
                return Ok(await Result<SelectList>.SuccessAsync(list));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }

        [HttpGet("DDLClaseroom")]
        public async Task<IActionResult> DDLClaseroom(int lang = 1)
        {
            try
            {
                var list = await ddlHelper.GetAnyLis<TClassRoomVw, int>("ClassRoomId", lang == 2 ? "FullName" : "FullName");
                return Ok(await Result<SelectList>.SuccessAsync(list));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        [HttpGet("DDLTimeslot")]
        public async Task<IActionResult> DDLTimeslot(int lang = 1)
        {
            try
            {
                var list = await ddlHelper.GetAnyLis<TTimeSlotVw, int>("Id", lang == 2 ? "FullSlotName" : "FullSlotName");
                return Ok(await Result<SelectList>.SuccessAsync(list));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        [HttpGet("DDLTeacherAssignments")]
        public async Task<IActionResult> DDLTeacherAssignments(int lang = 1)
        {
            try
            {
                var list = await ddlHelper.GetAnyLis<TTeacherAssignmentVw, int>("AssignmentId", lang == 2 ? "TeacherWithClass" : "TeacherWithClass");
                return Ok(await Result<SelectList>.SuccessAsync(list));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        [HttpGet("DDLSubject")]
        public async Task<IActionResult> DDLSubject(int lang = 1)
        {
            try
            {
                var list = await ddlHelper.GetAnyLis<TSubject, int>("Id", lang == 2 ? "Name" : "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }

        [HttpGet("DDLAllBranches")]
        public async Task<IActionResult> DDLAllBranches(int lang = 1)
        {
            //get all branches for all facilities
            try
            {
                var list = await ddlHelper.GetAnyLis<SysBranchVw, int>(b => b.Isdel == false, "BranchId", lang == 2 ? "BraName2" : "BraName");
                return Ok(await Result<SelectList>.SuccessAsync(list));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }

        [HttpGet("DDLBranchesPermission")]
        public async Task<IActionResult> DDLBranchesPermission(int lang = 1)
        {
            try
            {
                var branches = new List<int>();
                var braList = session.Branches.Split(",").ToList();
                if (braList != null && braList.Count > 0)
                {
                    foreach (var br in braList)
                    {
                        if (int.TryParse(br, out int braId))
                        {
                            branches.Add(braId);
                        }
                    }
                }
                var list = await ddlHelper.GetAnyLis<SysBranchVw, int>(b => b.Isdel == false && b.FacilityId == session.FacilityId && branches.Contains(b.BranchId), "BranchId", lang == 2 ? "BraName2" : "BraName");
                return Ok(await Result<SelectList>.SuccessAsync(list));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }


        /*[HttpGet("DDLJobCategories")]
        public async Task<IActionResult> DDLJobCategories(int lang = 1)
        {
            try
            {
                var list = await ddlHelper.GetByCategoryId(5, lang);
                return Ok(list);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("DDLBanks")]
        public async Task<IActionResult> DDLBanks(int lang = 1)
        {
            try
            {
                var list = await ddlHelper.GetByCategoryId(24, lang);
                return Ok(list);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("DDLContractTypes")]
        public async Task<IActionResult> DDLContractTypes(int lang = 1)
        {
            try
            {
                var list = await ddlHelper.GetByCategoryId(15, lang);
                return Ok(list);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        [HttpGet("DDLGenders")]
        public async Task<IActionResult> DDLGenders(int lang = 1)
        {
            try
            {
                var list = await ddlHelper.GetByCategoryId(12, lang);
                return Ok(list);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }*/


        [HttpGet("DDLSysGroups")]
        public async Task<IActionResult> DDLSysGroups(int lang = 1)
        {
            try
            {
                var groupIds = new List<int>();
                var getGroupIds = await configHelper.GetValue(105, session.FacilityId);
                if (!string.IsNullOrEmpty(getGroupIds))
                {
                    foreach (var group in getGroupIds.Split(","))
                    {
                        if (int.TryParse(group, out int gid))
                        {
                            groupIds.Add(gid);
                        }
                    }
                }
                var list = await ddlHelper.GetAnyLis<SysGroup, int>(b => b.Isdel == false && b.FacilityId == session.FacilityId && groupIds.Contains(b.GroupId), "GroupId", "GroupName");
                return Ok(await Result<SelectList>.SuccessAsync(list));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }


        [HttpGet("DDLDepartments")]
        public async Task<IActionResult> DDLDepartments()
        {
            try
            {
                var list = await ddlHelper.GetAnyLis<SysDepartment, long>((d => d.TypeId == 1 && d.IsDeleted == false && d.StatusId == 1 && (d.IsShare == true || d.FacilityId == session.FacilityId)), "Id", (session.Language == 2) ? "Name2" : "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }


        [HttpGet("DDLLocations")]
        public async Task<IActionResult> DDLLocations(int lang = 1)
        {
            try
            {
                var list = await ddlHelper.GetAnyLis<SysDepartment, long>(d => d.TypeId == 2 && d.IsDeleted == false && d.StatusId == 1 && (d.IsShare == true || d.FacilityId == session.FacilityId), "Id", lang == 2 ? "Name2" : "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }









    }
}
