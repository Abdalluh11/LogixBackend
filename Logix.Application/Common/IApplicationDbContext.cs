using Logix.Domain.ACC;
using Logix.Domain.Hotel;
using Logix.Domain.HR;
using Logix.Domain.Main;
using Logix.Domain.SchoolSchedule;
using Microsoft.EntityFrameworkCore;


namespace Logix.Application.Common
{
    public interface IApplicationDbContext
    {

        #region ============== Main ======================
        DbSet<SysSystem> SysSystems { get; }
        DbSet<SysScreen> SysScreens { get; }
        DbSet<SysAnnouncement> SysAnnouncements { get; }
        DbSet<SysAnnouncementVw> SysAnnouncementVws { get; }
        DbSet<SysAnnouncementLocationVw> SysAnnouncementLocationVws { get; }
        DbSet<SysLookupCategory> SysLookupCategories { get; }
        DbSet<SysLookupData> SysLookupData { get; }
        DbSet<SysLookupDataVw> SysLookupDataVws { get; }
        DbSet<SysDepartment> SysDepartments { get; }
        DbSet<SysDepartmentVw> SysDepartmentVws { get; }
        DbSet<SysDepartmentCatagory> SysDepartmentCatagories { get; }
        DbSet<SysGroup> SysGroups { get; }
        DbSet<SysGroupVw> SysGroupVws { get; }
        DbSet<SysScreenPermission> SysScreenPermissions { get; }
        DbSet<SysScreenPermissionVw> SysScreenPermissionVws { get; }
        DbSet<SysBranchVw> SysBranchVws { get; }
        DbSet<SysNotification> SysNotifications { get; }
        DbSet<SysNotificationsVw> SysNotificationsVws { get; }
        DbSet<SysProperty> SysProperties { get; }
        DbSet<SysPropertiesVw> SysPropertiesVws { get; }
        DbSet<SysPropertyValue> SysPropertyValues { get; }
        DbSet<SysPropertyValuesVw> SysPropertyValuesVws { get; }
        DbSet<SysScreenProperty> SysScreenProperties { get; }
        DbSet<SysScreenPermissionProperty> SysScreenPermissionProperties { get; }
        DbSet<SysScreenPermissionPropertiesVw> SysScreenPermissionPropertiesVws { get; }
        DbSet<SysCustomerGroupAccount> SysCustomerGroupAccounts { get; }
        DbSet<SysCustomerGroupAccountsVw> SysCustomerGroupAccountsVws { get; }
        DbSet<SysLicense> SysLicenses { get; }
        DbSet<SysLicensesVw> SysLicensesVws { get; }
        DbSet<SysFavMenu> SysFavMenus { get; }
        DbSet<SysFile> SysFiles { get; }

        DbSet<InvestBranch> InvestBranches { get; }
        DbSet<InvestBranchVw> InvestBranceshVws { get; }

        DbSet<SysCurrency> SysCurrency { get; }
        DbSet<SysCurrencyListVw> SysCurrencyListVws { get; }

        DbSet<SysExchangeRate> SysExchangeRates { get; }
        DbSet<SysExchangeRateVw> SysExchangeRatesVws { get; }
        DbSet<SysExchangeRateListVW> SysExchangeRateListsVws { get; }

        DbSet<SysUser> SysUsers { get; }
        DbSet<SysUserVw> SysUserVws { get; }
        DbSet<SysScreenInstalled> SysScreenInstalleds { get; }
        DbSet<SysScreenInstalledVw> SysScreenInstalledVws { get; }
        DbSet<SysTasksVw> SysTasksVws { get; }
        DbSet<SysCites> SysCites { get; }

        DbSet<SysCustomerBranch> SysCustomerBranches { get; }
        DbSet<SysCustomerBranchVw> SysCustomerBranchVws { get; }
        DbSet<SysCustomerCoType> SysCustomerCoTypes { get; }

        DbSet<SysPoliciesProcedure> SysPoliciesProcedures { get; }
        DbSet<SysPoliciesProceduresVw> SysPoliciesProceduresVws { get; }

        DbSet<SysVatGroup> SysVatGroups { get; }
        DbSet<SysCustomerVw> SysCustomerVws { get; }
        DbSet<SysCustomerContact> SysCustomerContacts { get; }
        DbSet<SysCustomerContactVw> SysCustomerContactVws { get; }
        DbSet<SysCustomerFile> SysCustomerFiles { get; }
        DbSet<SysCustomerFilesVw> SysCustomerFilesVws { get; }

        DbSet<SysTemplate> SysTemplates { get; }
        DbSet<SysTemplateVw> SysTemplateVws { get; }

        DbSet<SysForm> SysForms { get; }
        DbSet<SysFormsVw> SysFormsVws { get; }

        DbSet<SysSettingExport> SysSettingExports { get; }
        DbSet<SysSettingExportVw> SysSettingExportVws { get; }
        DbSet<SysActivityLog> SysActivityLogs { get; }
        DbSet<SysActivityLogVw> SysActivityLogVws { get; }
        DbSet<SysUserLogTime> SysUserLogTimes { get; }
        DbSet<SysUserLogTimeVw> SysUserLogTimeVws { get; }
        DbSet<SysUserTracking> SysUserTrackings { get; }
        DbSet<SysUserTrackingVw> SysUserTrackingVws { get; }


        DbSet<SysUserType> SysUserTypes { get; }
        DbSet<SysUserType2> SysUserTypes2 { get; }

        DbSet<SysVersion> SysVersions { get; }

        DbSet<SysDynamicAttribute> SysDynamicAttributes { get; }
        DbSet<SysDynamicAttributesVw> SysDynamicAttributesVws { get; }
        DbSet<SysDynamicAttributeDataType> SysDynamicAttributeDataTypes { get; }
        DbSet<SysScreenVw> SysScreenVws { get; }
        DbSet<SysVatGroupVw> SysVatGroupVws { get; }
        DbSet<SysMailServer> SysMailServer { get; }
        DbSet<SysCountry> SysCountrys { get; }
        DbSet<SysCountryVw> SysCountryVws { get; }

        DbSet<SysNotificationsMang> SysNotificationsMangs { get; }
        DbSet<SysNotificationsMangVw> SysNotificationsMangVws { get; }

        DbSet<SysTable> SysTables { get; }
        DbSet<SysTableField> SysTableFields { get; }

        DbSet<SysActivityType> SysActivityTypes { get; }
        DbSet<SysPackagesPropertyValue> SysPackagesPropertyValue { get; }

        #endregion

        #region ============ ACC ==============================================================================

        DbSet<AccAccount> AccAccounts { get; }
        DbSet<AccFinancialYear> AccFinancialYears { get; }
        DbSet<AccFacility> AccFacilities { get; }
        DbSet<AccFacilitiesVw> AccFacilitiesVws { get; }
        DbSet<AccPeriod> AccPeriods { get; }
        DbSet<AccCostCenterVws> AccCostCenterVws { get; }
        DbSet<AccCostCenter> AccCostCenter { get; }

        DbSet<AccAccountsVw> AccAccountsVw { get; }



        DbSet<AccPeriodDateVws> AccPeriodDateVws { get; }

        DbSet<AccAccountsSubHelpeVw> AccAccountsSubHelpeVws { get; }
        DbSet<AccCostCenteHelpVw> AccCostCenteHelpVws { get; }
        DbSet<AccAccountsLevel> AccAccountsLevels { get; }
        DbSet<AccCertificateSetting> AccCertificateSettings { get; }
        DbSet<AccJournalMasterStatus> AccJournalMasterStatus { get; }
        DbSet<AccSettlementSchedule> AccSettlementSchedules { get; }
        DbSet<AccReconciliation> AccReconciliations { get; }
        DbSet<AccReceivablesPayablesTransaction> AccReceivablesPayablesTransactions { get; }

        //public DbSet<AccBank> AccBanks  { get; }
        #endregion --------- End ACC --------------------------------------------------------------------------

        #region ============ HR ==============================================================================
        DbSet<HrHoliday> HrHolidays { get; }
        DbSet<HrHolidayVw> HrHolidayVws { get; }
        DbSet<HrEmpWorkTime> HrEmpWorkTimes { get; }
        #endregion --------- End HR -------------------------------------------------------------------------- 

        #region =============hotel================================

        DbSet<HotWelcomeKitItem> HotWelcomeKitItems { get; }
        DbSet<HotWelcomeKit> HotWelcomeKits { get; }
        DbSet<HotWaitlist> hots { get; }
        DbSet<HotTransactionType> hotTransactionTypes { get; }
        DbSet<HotTax> hotTaxes { get; }

        DbSet<HotVisitReason> hotVisitReasons { get; }
        #endregion ============= end hotel================== 

        #region ============== SchoolSchedule ======================
        DbSet<TTeacher> TTeachers { get; }
        DbSet<TSubject> TSubjects { get; }
        DbSet<TSchool> TSchools { get; }
        DbSet<TGrade> TGrades { get; }
        DbSet<TTeacherAssignment> TTeacherAssignments { get; }
        DbSet<TTimeSlot> TTimeSlots { get; }
        DbSet<TSchedule> TSchedules { get; }
        DbSet<TTecherVw> TTecherVw { get; }
        DbSet<TGradeVw> TGradeVw { get; }
        DbSet<TClassRoomVw> TClassRoomVw { get; }
        DbSet<TScheduleFullVw> TScheduleFullVw { get; }
        DbSet<TTeacherAssignmentVw> TTeacherAssignmentVw { get; }



        #endregion ============= end SchoolSchedule================== 

        Task<int> SaveChangesAsync(CancellationToken cancellationToken);
    }
}