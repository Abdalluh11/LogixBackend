
using Logix.Application.Common;
using Logix.Application.DTOs.Main;
using Logix.Domain.ACC;
using Logix.Domain.Base;
using Logix.Domain.Hotel;
using Logix.Domain.HR;
using Logix.Domain.Main;
using Logix.Domain.SchoolSchedule;
using Logix.Domain.WH;
using Logix.Infrastructure.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using static QuestPDF.Helpers.Colors;

namespace Logix.Infrastructure.DbContexts
{
    public class ApplicationDbContext : DbContext, IApplicationDbContext
    {
        private readonly ISessionHelper session;

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options, ISessionHelper session) : base(options)
        {
            this.session = session;
        }
		/*   Each region is for one system entities   */


		#region ============ ACC ==============================================================================

		public DbSet<AccAccount> AccAccounts { get; private set; }
		public DbSet<AccFinancialYear> AccFinancialYears { get; private set; }
		public DbSet<AccFacility> AccFacilities { get; private set; }
		public DbSet<AccFacilitiesVw> AccFacilitiesVws { get; private set; }
		public DbSet<AccPeriod> AccPeriods { get; private set; }
		public DbSet<AccCostCenterVws> AccCostCenterVws { get; private set; }

		public DbSet<AccCostCenter> AccCostCenter { get; private set; }

		public DbSet<AccAccountsVw> AccAccountsVw { get; private set; }



		public DbSet<AccPeriodDateVws> AccPeriodDateVws { get; private set; }

		public DbSet<AccAccountsSubHelpeVw> AccAccountsSubHelpeVws { get; private set; }
		public DbSet<AccCostCenteHelpVw> AccCostCenteHelpVws { get; private set; }
		public DbSet<AccAccountsLevel> AccAccountsLevels { get; private set; }
		public DbSet<AccCertificateSetting> AccCertificateSettings { get; private set; }
		public DbSet<AccJournalMasterStatus> AccJournalMasterStatus { get; private set; }
		public DbSet<AccSettlementSchedule> AccSettlementSchedules { get; private set; }
		public DbSet<AccReconciliation> AccReconciliations { get; private set; }
		public DbSet<AccReceivablesPayablesTransaction> AccReceivablesPayablesTransactions { get; private set; }


		//public DbSet<AccBank> AccBanks { get; private set; }
		#endregion --------- End ACC -------------------------------------------------------------------------- 

		#region ============ HR ==============================================================================
		public DbSet<HrHoliday> HrHolidays { get; private set; }
		public DbSet<HrHolidayVw> HrHolidayVws { get; private set; }
		public DbSet<HrEmpWorkTime> HrEmpWorkTimes { get; private set; }


		#endregion --------- End HR -------------------------------------------------------------------------- 

		#region ============  Hotel ==============================================================================

		public DbSet<HotWelcomeKitItem> HotWelcomeKitItems { get; private set; }

		public DbSet<HotWelcomeKit> HotWelcomeKits { get; private set; }

		public DbSet<HotWaitlist> hots { get; private set; }

		public DbSet<HotVisitReason> hotVisitReasons { get; private set; }

		public DbSet<HotTransactionType> hotTransactionTypes { get; private set; }

		public DbSet<HotTax> hotTaxes { get; private set; }



		#endregion --------- End Hotel -------------------------------------------------------------------------- 

		#region========================SchoolSchedule========================================
		public DbSet<TTeacher> TTeachers { get; private set; }
		public DbSet<TSchool> TSchools { get; private set; }
		public DbSet<TSubject> TSubjects { get; private set; }
		public DbSet<TGrade> TGrades { get; private set; }
		public DbSet<TTeacherAssignment> TTeacherAssignments { get; private set; }
		public DbSet<TTimeSlot> TTimeSlots { get; private set; }
		public DbSet<TSchedule> TSchedules { get; private set; }
		public DbSet<TTecherVw> TTecherVw { get; private set; }
		public DbSet<TGradeVw> TGradeVw { get; private set; }
		public DbSet<TClassRoomVw> TClassRoomVw { get; private set; }
		public DbSet<TTeacherAssignment> TClassRooms { get; private set; }
		public DbSet<TScheduleFullVw> TScheduleFullVw { get; private set; }
		public DbSet<TTeacherAssignmentVw> TTeacherAssignmentVw { get; private set; }
		public DbSet<TTimeSlotVw> TTimeSlotVw { get; private set; }
		public DbSet<TTeacherScheduleVw> TTeacherScheduleVws { get; set; }
		public DbSet<TClassScheduleVw> TClassScheduleVws { get; set; }



		#endregion==================end SchoolSchedule============================

		#region ============ Main ===========================================================================
		public DbSet<SysCalendar> SysCalendars { get; private set; }
        public DbSet<SysNotificationsSetting> SysNotificationsSettings { get; private set; }
        public DbSet<SysNotificationsSettingVw> SysNotificationsSettingVws { get; private set; }
        public DbSet<SysSystem> SysSystems { get; private set; }
        public DbSet<SysScreen> SysScreens { get; private set; }
        public DbSet<SysAnnouncement> SysAnnouncements { get; private set; }
        public DbSet<SysAnnouncementVw> SysAnnouncementVws { get; private set; }
        public DbSet<SysAnnouncementLocationVw> SysAnnouncementLocationVws { get; private set; }
        public DbSet<SysLookupCategory> SysLookupCategories { get; private set; }
        public DbSet<SysLookupData> SysLookupData { get; private set; }
        public DbSet<SysLookupDataVw> SysLookupDataVws { get; private set; }
        public DbSet<SysDepartment> SysDepartments { get; private set; }
        public DbSet<SysDepartmentVw> SysDepartmentVws { get; private set; }
        public DbSet<SysDepartmentCatagory> SysDepartmentCatagories { get; private set; }
        public DbSet<SysGroup> SysGroups { get; private set; }
        public DbSet<SysGroupVw> SysGroupVws { get; private set; }
        public DbSet<SysScreenPermission> SysScreenPermissions { get; private set; }
        public DbSet<SysScreenPermissionVw> SysScreenPermissionVws { get; private set; }
        public DbSet<MainListDto> MainListDtos { get; private set; }
        public DbSet<SubListDto> SubListDtos { get; private set; }
        public DbSet<SysBranchVw> SysBranchVws { get; private set; }
        public DbSet<SysNotification> SysNotifications { get; private set; }
        public DbSet<SysNotificationsVw> SysNotificationsVws { get; private set; }
        public DbSet<SysProperty> SysProperties { get; private set; }
        public DbSet<SysPropertiesVw> SysPropertiesVws { get; private set; }
        public DbSet<SysPropertyValue> SysPropertyValues { get; private set; }
        public DbSet<SysPropertyValuesVw> SysPropertyValuesVws { get; private set; }
        public DbSet<SysScreenProperty> SysScreenProperties { get; private set; }
        public DbSet<SysScreenPermissionProperty> SysScreenPermissionProperties { get; private set; }
        public DbSet<SysScreenPermissionPropertiesVw> SysScreenPermissionPropertiesVws { get; private set; }


        public DbSet<SysCustomerGroupAccount> SysCustomerGroupAccounts { get; private set; }
        public DbSet<SysCustomerGroupAccountsVw> SysCustomerGroupAccountsVws { get; private set; }
        public DbSet<SysLicense> SysLicenses { get; private set; }
        public DbSet<SysLicensesVw> SysLicensesVws { get; private set; }
        public DbSet<SysFavMenu> SysFavMenus { get; private set; }
        public DbSet<SysFile> SysFiles { get; private set; }

        public DbSet<InvestBranch> InvestBranches { get; set; } = null!;
        public DbSet<InvestBranchVw> InvestBranceshVws { get; set; } = null!;
        public DbSet<SysCurrency> SysCurrency { get; private set; } = null!;
        public DbSet<SysCurrencyListVw> SysCurrencyListVws { get; private set; } = null!;

        public DbSet<SysExchangeRate> SysExchangeRates { get; private set; } = null!;
        public DbSet<SysExchangeRateVw> SysExchangeRatesVws { get; private set; } = null!;
        public DbSet<SysExchangeRateListVW> SysExchangeRateListsVws { get; private set; } = null!;

        public DbSet<SysUser> SysUsers { get; private set; }
        public DbSet<SysUserVw> SysUserVws { get; private set; }
        public DbSet<SysScreenInstalled> SysScreenInstalleds { get; private set; }
        public DbSet<SysScreenInstalledVw> SysScreenInstalledVws { get; private set; }

        public DbSet<SysTasksVw> SysTasksVws { get; private set; }

        public DbSet<SysCustomerBranch> SysCustomerBranches { get; private set; }
        public DbSet<SysCustomerBranchVw> SysCustomerBranchVws { get; private set; }
        public DbSet<SysCites> SysCites { get; private set; }
        public DbSet<SysCustomerCoType> SysCustomerCoTypes { get; private set; }

        public DbSet<SysPoliciesProcedure> SysPoliciesProcedures { get; private set; }
        public DbSet<SysPoliciesProceduresVw> SysPoliciesProceduresVws { get; private set; }
        public DbSet<SysVatGroup> SysVatGroups { get; private set; }
        public DbSet<SysCustomerVw> SysCustomerVws { get; private set; }

        public DbSet<SysCustomerContact> SysCustomerContacts { get; private set; }
        public DbSet<SysCustomerContactVw> SysCustomerContactVws { get; private set; }
        public DbSet<SysCustomerFile> SysCustomerFiles { get; private set; }
        public DbSet<SysCustomerFilesVw> SysCustomerFilesVws { get; private set; }

        public DbSet<SysTemplate> SysTemplates { get; private set; }
        public DbSet<SysTemplateVw> SysTemplateVws { get; private set; }
        public DbSet<SysForm> SysForms { get; private set; }
        public DbSet<SysFormsVw> SysFormsVws { get; private set; }

        public DbSet<SysSettingExport> SysSettingExports { get; private set; }
        public DbSet<SysSettingExportVw> SysSettingExportVws { get; private set; }

        public DbSet<SysActivityLog> SysActivityLogs { get; private set; }
        public DbSet<SysActivityLogVw> SysActivityLogVws { get; private set; }


        public DbSet<SysUserLogTime> SysUserLogTimes { get; private set; }
        public DbSet<SysUserLogTimeVw> SysUserLogTimeVws { get; private set; }

        public DbSet<SysUserTracking> SysUserTrackings { get; private set; }
        public DbSet<SysUserTrackingVw> SysUserTrackingVws { get; private set; }

        public DbSet<SysUserType> SysUserTypes { get; private set; }
        public DbSet<SysUserType2> SysUserTypes2 { get; private set; }

        public DbSet<SysVersion> SysVersions { get; private set; }

        public DbSet<SysDynamicAttribute> SysDynamicAttributes { get; private set; }
        public DbSet<SysDynamicAttributesVw> SysDynamicAttributesVws { get; private set; }
        public DbSet<SysDynamicAttributeDataType> SysDynamicAttributeDataTypes { get; private set; }
        public DbSet<SysScreenVw> SysScreenVws { get; private set; }
        public DbSet<SysVatGroupVw> SysVatGroupVws { get; private set; }
        public DbSet<MonthDay> MonthDays { get; private set; }
        public DbSet<SysMailServer> SysMailServer { get; private set; }
        public DbSet<SysCountry> SysCountrys { get; private set; }
        public DbSet<SysCountryVw> SysCountryVws { get; private set; }
        public DbSet<SysNotificationsMang> SysNotificationsMangs { get; private set; }
        public DbSet<SysNotificationsMangVw> SysNotificationsMangVws { get; private set; }

        public DbSet<SysTable> SysTables { get; private set; }
        public DbSet<SysTableField> SysTableFields { get; private set; }

        public DbSet<SysActivityType> SysActivityTypes { get; private set; }
        public DbSet<SysPackagesPropertyValue> SysPackagesPropertyValue { get; private set; }

        #endregion ------------------ End Main ---------------------------------------------------------------

        #region======= WH =============================================================== 
        // WhUnit
        public virtual DbSet<WhUnit> WhUnits { get; private set; }
        // WhInventory Module
        public virtual DbSet<WhCloseInventory> WhCloseInventories { get; set; }
        public virtual DbSet<WhInventoriesDetail> WhInventoriesDetailes { get; set; }
        public virtual DbSet<WhInventoriesMaster> WhInventoriesMasters { get; set; } 
        public virtual DbSet<WhInventoriesStatus> WhInventoriesStatuses { get; set; } 
        public virtual DbSet<WhInventoriesTransactionsType> WhInventoriesTransactionsTypes { get; set; } 
        public virtual DbSet<WhInventory> WhInventories { get; set; }
        public virtual DbSet<WhInventorySection> WhInventorySections { get; set; }
        public virtual DbSet<WhInventorySectionsEmp> WhInventorySectionsEmps { get; set; } 
        public virtual DbSet<WhItemsInventory> WhItemsInventories { get; set; } 
        // Inventory Module Views
        public virtual DbSet<WhCloseInventoryVw> WhCloseInventoryVws { get; set; } 
        public virtual DbSet<WhInventoriesMasterVw> WhInventoriesMasterVws { get; set; }
        public virtual DbSet<WhInventorySectionsEmpVw> WhInventorySectionsEmpVws { get; set; }
        public virtual DbSet<WhInventorySectionsVw> WhInventorySectionsVws { get; set; }
        public virtual DbSet<WhInventoriesDetailesVw> WhInventoriesDetailesVws { get; private set; }
        public virtual DbSet<WhInventoriesVw> WhInventoriesVws { get; private set; }




        #endregion--------------------  End WH -----------------------------------------------------
        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = new CancellationToken())
        {
            foreach (EntityEntry<TraceEntity> entry in ChangeTracker.Entries<TraceEntity>())
            {
                switch (entry.State)
                {
                    case EntityState.Added:
                        entry.Entity.CreatedBy = session.UserId;
                        entry.Entity.CreatedOn = DateTime.UtcNow;
                        entry.Entity.IsDeleted = false;
                        break;
                    case EntityState.Modified:
                        entry.Entity.ModifiedBy = session.UserId;
                        entry.Entity.ModifiedOn = DateTime.UtcNow;
                        break;
                    case EntityState.Deleted:
                        entry.Entity.ModifiedBy = session.UserId;
                        entry.Entity.ModifiedOn = DateTime.UtcNow;
                        entry.Entity.IsDeleted = true;
                        break;
                }

            }

            return await base.SaveChangesAsync(cancellationToken);
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            /*            //base.OnModelCreating(modelBuilder);
             //#region ========= Main ======================================================================
             //modelBuilder.ApplyConfiguration(new SysCalendarConfig());
             //modelBuilder.ApplyConfiguration(new SysSystemConfig());
             //modelBuilder.ApplyConfiguration(new SysScreenConfig());
             //modelBuilder.ApplyConfiguration(new SysAnnouncementConfig());
             //modelBuilder.ApplyConfiguration(new SysAnnouncementVwConfig());
             //modelBuilder.ApplyConfiguration(new SysAnnouncementLocationVwConfig());
             //modelBuilder.ApplyConfiguration(new SysLookupCategoryConfig());
             //modelBuilder.ApplyConfiguration(new SysLookupDataConfig());
             //modelBuilder.ApplyConfiguration(new SysLookupDataVwConfig());
             //modelBuilder.ApplyConfiguration(new SysLookupCategoryConfig());
             //modelBuilder.ApplyConfiguration(new SysDepartmentConfig());
             //modelBuilder.ApplyConfiguration(new SysDepartmentVwConfig());
             //modelBuilder.ApplyConfiguration(new SysDepartmentCatagoryConfig());
             //modelBuilder.ApplyConfiguration(new SysUserConfig());
             //modelBuilder.ApplyConfiguration(new SysGroupConfig());
             //modelBuilder.ApplyConfiguration(new SysGroupVwConfig());
             //modelBuilder.ApplyConfiguration(new SysScreenPermissionConfig());
             //modelBuilder.ApplyConfiguration(new SysScreenPermissionVwConfig());
             //modelBuilder.ApplyConfiguration(new SysBranchVwConfig());
             //modelBuilder.ApplyConfiguration(new SysNotificationConfig());
             //modelBuilder.ApplyConfiguration(new SysNotificationsVwConfig());
             //modelBuilder.ApplyConfiguration(new SysPropertyConfig());
             //modelBuilder.ApplyConfiguration(new SysPropertiesVwConfig());
             //modelBuilder.ApplyConfiguration(new SysPropertyValuesVwConfig());
             //modelBuilder.ApplyConfiguration(new SysScreenPropertyConfig());
             //modelBuilder.ApplyConfiguration(new SysScreenPermissionPropertyConfig());
             //modelBuilder.ApplyConfiguration(new SysScreenPermissionPropertiesVwConfig());
             //modelBuilder.ApplyConfiguration(new SysLicenseConfig());
             //modelBuilder.ApplyConfiguration(new SysLicenseVwConfig());
             //modelBuilder.ApplyConfiguration(new SysFavMenuConfig());
             //modelBuilder.ApplyConfiguration(new SysFileConfig());

             //modelBuilder.ApplyConfiguration(new InvestBranchConfig());
             //modelBuilder.ApplyConfiguration(new InvestBranchVwConfig());

             //modelBuilder.ApplyConfiguration(new SysCurrencyConfig());
             //modelBuilder.ApplyConfiguration(new SysCurrencyListVwConfig());

             //modelBuilder.ApplyConfiguration(new SysExchangeRateConfig());
             //modelBuilder.ApplyConfiguration(new SysExchangeRateVwConfig());
             //modelBuilder.ApplyConfiguration(new SysExchangeRateListVWConfig());

             //modelBuilder.ApplyConfiguration(new SysScreenInstalledConfig());
             //modelBuilder.ApplyConfiguration(new SysScreenInstalledVwConfig());
             //modelBuilder.ApplyConfiguration(new SysTasksVwConfig());
             //modelBuilder.ApplyConfiguration(new SysCustomerBranchConfig());
             //modelBuilder.ApplyConfiguration(new SysCustomerBranchVwConfig());
             //modelBuilder.ApplyConfiguration(new SysCitesConfig());
             //modelBuilder.ApplyConfiguration(new SysUserVwConfig());
             //modelBuilder.ApplyConfiguration(new SysVatGroupConfig());

             //modelBuilder.ApplyConfiguration(new SysPoliciesProcedureConfig());
             //modelBuilder.ApplyConfiguration(new SysPoliciesProceduresVwConfig());


             //modelBuilder.ApplyConfiguration(new SysCustomerVwConfig());

             //modelBuilder.ApplyConfiguration(new SysCustomerFileConfig());
             //modelBuilder.ApplyConfiguration(new SysCustomerFilesVwConfig());

             //modelBuilder.ApplyConfiguration(new SysTemplateConfig());
             //modelBuilder.ApplyConfiguration(new SysTemplateVwConfig());

             //modelBuilder.ApplyConfiguration(new SysFormConfig());
             //modelBuilder.ApplyConfiguration(new SysFormVwConfig());
             //modelBuilder.ApplyConfiguration(new SysFormVwConfig());

             //modelBuilder.ApplyConfiguration(new SysSettingExportConfig());
             //modelBuilder.ApplyConfiguration(new SysSettingExportVwConfig());

             //modelBuilder.ApplyConfiguration(new SysActivityLogConfig());
             //modelBuilder.ApplyConfiguration(new SysActivityLogVwConfig());


             //modelBuilder.ApplyConfiguration(new SysUserLogTimeConfig());
             //modelBuilder.ApplyConfiguration(new SysUserLogTimeVwConfig());

             //modelBuilder.ApplyConfiguration(new SysUserTrackingConfig());
             //modelBuilder.ApplyConfiguration(new SysUserTrackingVwConfig());

             //modelBuilder.ApplyConfiguration(new SysUserTypeConfig());
             //modelBuilder.ApplyConfiguration(new SysUserType2Config());

             //modelBuilder.ApplyConfiguration(new SysDynamicAttributeConfig());
             //modelBuilder.ApplyConfiguration(new SysDynamicAttributesVwConfig());
             //modelBuilder.ApplyConfiguration(new SysDynamicAttributeDataTypeConfig());
             //modelBuilder.ApplyConfiguration(new SysScreenVwConfig());
             //modelBuilder.ApplyConfiguration(new SysVatGroupVwConfig());

             //modelBuilder.ApplyConfiguration(new SysNotificationsSettingConfig());
             //modelBuilder.ApplyConfiguration(new SysNotificationsSettingVwConfig());
             //modelBuilder.ApplyConfiguration(new SysMailServerConfig());
             //modelBuilder.ApplyConfiguration(new SysCountryConfig());
             //modelBuilder.ApplyConfiguration(new SysCountryVwConfig());

             //modelBuilder.ApplyConfiguration(new SysNotificationsMangConfig());
             //modelBuilder.ApplyConfiguration(new SysNotificationsMangVwConfig());

             //modelBuilder.ApplyConfiguration(new SysTableConfig());
             //modelBuilder.ApplyConfiguration(new SysTableFieldConfig());

             //modelBuilder.ApplyConfiguration(new SysPackagesPropertyValueConfig());

             //#endregion ------- End Main -------------------------------------------------------------------

             //#region ========= ACC ======================================================================

             //modelBuilder.ApplyConfiguration(new AccAccountConfig());
             //modelBuilder.ApplyConfiguration(new AccFacilityConfig());
             //modelBuilder.ApplyConfiguration(new AccFacilitiesVwConfig());
             //modelBuilder.ApplyConfiguration(new AccFinancialYearConfig());
             //modelBuilder.ApplyConfiguration(new AccPeriodsConfig());
             //modelBuilder.ApplyConfiguration(new AccCostCenterConfig());
             //modelBuilder.ApplyConfiguration(new AccCostCenterVwsConfig());
             //modelBuilder.ApplyConfiguration(new AccAccountsVwConfig());
             //modelBuilder.ApplyConfiguration(new AccPeriodDateVwsConfig());
             //modelBuilder.ApplyConfiguration(new AccAccountsSubHelpeVwConfig());
             //modelBuilder.ApplyConfiguration(new AccCostCenteHelpVwConfig());
             //modelBuilder.ApplyConfiguration(new AccAccountsLevelConfig());
             //modelBuilder.ApplyConfiguration(new AccCertificateSettingConfig());
             //modelBuilder.ApplyConfiguration(new AccJournalMasterStatuslConfig());
             //modelBuilder.ApplyConfiguration(new AccSettlementSchedulelConfig());
             //modelBuilder.ApplyConfiguration(new AccReconciliationlConfig());
             //modelBuilder.ApplyConfiguration(new AccReceivablesPayablesTransactionlConfig());
             //#endregion ------- End ACC -------------------------------------------------------------------

             //#region ============ HR ==============================================================================
             //modelBuilder.ApplyConfiguration(new HrHolidayConfig());
             //modelBuilder.ApplyConfiguration(new HrHolidayVwConfig());
             //modelBuilder.ApplyConfiguration(new HrEmpWorkTimeConfig());
             //#endregion --------- End HR -------------------------------------------------------------------------- 

             //#region========================Hotel=============================
             //modelBuilder.ApplyConfiguration(new HotWelcomeKitItemConfig());
             //modelBuilder.ApplyConfiguration(new HotWelcomeKitConfig());
             //modelBuilder.ApplyConfiguration(new HotWaitlistConfig());
             //modelBuilder.ApplyConfiguration(new HotVisitReasonConfig());
             //#endregion==================end Hotel============================
             //#region========================SchoolSchedule====================
             //modelBuilder.ApplyConfiguration(new TTeacherConfig());
             //modelBuilder.ApplyConfiguration(new SchoolConfig());
             //modelBuilder.ApplyConfiguration(new TGradeConfig());
             //modelBuilder.ApplyConfiguration(new TSubjectConfig());
             //modelBuilder.ApplyConfiguration(new TTeacherAssignmentConfig());
             //modelBuilder.ApplyConfiguration(new TTimeSlotConfig());
             //modelBuilder.ApplyConfiguration(new TScheduleConfig());
             //modelBuilder.ApplyConfiguration(new TTecherVwConfig());
             //modelBuilder.ApplyConfiguration(new TGradeVwConfig());
             //modelBuilder.ApplyConfiguration(new TClassRoomVwConfig());
             //modelBuilder.ApplyConfiguration(new TClassRoomConfig());
             //modelBuilder.ApplyConfiguration(new TScheduleFullVwConfig());
             //modelBuilder.ApplyConfiguration(new TTeacherAssignmentVwConfig());
             //modelBuilder.ApplyConfiguration(new TTimeSlotVwConfig());
             //modelBuilder.ApplyConfiguration(new TTeacherScheduleVwConfig());
             //modelBuilder.ApplyConfiguration(new TClassScheduleVwConfig());

             //#endregion==================end SchoolSchedule===================


             //#region========= WH ==================================================================






             //#endregion---------- End WH ----------------------------------------------------------
            */


            _ = modelBuilder.ApplyConfigurationsFromAssembly(
                typeof(ApplicationDbContext).Assembly
            );

            base.OnModelCreating(modelBuilder);



        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            //if (!optionsBuilder.IsConfigured)
            //{
            //    optionsBuilder.UseSqlServer("Name=LogixLocal");
            //}

            if (!optionsBuilder.IsConfigured)
            {
                _ = optionsBuilder.UseSqlServer("Server=localhost,1433;Database=LogixAngular;User Id=sa;Password=abdullah22@;TrustServerCertificate=True;");
            }
        }
        //   partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
