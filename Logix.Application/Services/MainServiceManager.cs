using Logix.Application.Interfaces.IServices.Main;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Interfaces.IServices.Main;

namespace Logix.Application.Services
{
    public class MainServiceManager : IMainServiceManager
    {
        private readonly ISysSystemService sysSystemService;
        private readonly ISysScreenService sysScreenService;
        private readonly ISysAnnouncementService sysAnnouncementService;
        private readonly ISysLookupDataService sysLookupDataService;
        private readonly ISysLookupCategoryService sysLookupCategoryService;
        private readonly ISysDepartmentCatagoryService sysDepartmentCatagoryService;
        private readonly ISysGroupService sysGroupService;
        private readonly ISysScreenPermissionService sysScreenPermissionService;
        private readonly ISysNotificationService sysNotificationService;
        private readonly ISysPropertyService sysPropertyService;
        private readonly ISysPropertyValueService sysPropertyValueService;
        private readonly ISysScreenPropertyService sysScreenPropertyService;
        private readonly ISysScreenPermissionPropertyService sysScreenPermissionPropertyService;

        private readonly ISysCustomerTypeService sysCustomerTypeService;
        private readonly ISysCustomerGroupAccountService sysCustomerGroupAccountService;
        private readonly ISysLicenseService sysLicenseService;

        private readonly ISysFavMenuService sysFavMenuService;
        private readonly ISysFileService sysFileService;
        private readonly ISysCurrencyService sysCurrencyService;
        private readonly ISysExchangeRateService sysExchangeRateService;
        private readonly ISysCitesService sysCitesService;
        private readonly IInvestBranchService investBranchService;

        private readonly ISysCustomerBranchService sysCustomerBranchService;
        private readonly ISysCustomerCoTypeService sysCustomerCoTypeService;
        private readonly ISysPoliciesProcedureService sysPoliciesProcedureService;
        private readonly ISysVatGroupService sysVatGroupService;

        private readonly ISysTemplateService sysTemplateService;
        private readonly ISysFormService sysFormService;
        private readonly ISysCustomerFileService sysCustomerFileService;
        private readonly ISysCustomerContactService sysCustomerContactService;

        private readonly ISysScreenInstalledService sysScreenInstalledService;

        private readonly IInvestEmployeeService investEmployeeService;

        private readonly ISysUserLogTimeService sysUserLogTimeService;
        private readonly ISysVersionService sysVersionService;
        private readonly ISysScreenWorkflowService sysScreenWorkflowService;

        private readonly ISysDynamicAttributeService sysDynamicAttributeService;
        private readonly IMonthDayService monthDayService;

        private readonly ISysUserService sysUserService;

        private readonly ISysNotificationsSettingService sysNotificationsSettingService;

        private readonly ISysActivityLogService sysActivityLogService;
        private readonly ISysMailServerService sysMailServerService;

        private readonly ISysCountryService sysCountryService;

        private readonly ISysNotificationsMangService sysNotificationsMangService;
        private readonly ISysPackagesPropertyValueService sysPackagesPropertyValueService;
        private readonly IPasswordEncryptionService passwordEncryptionService;

        public MainServiceManager(
            ISysNotificationsSettingService sysNotificationsSettingService,
            ISysSystemService sysSystemService,
            ISysScreenService sysScreenService,
            ISysAnnouncementService sysAnnouncementService,
            ISysLookupDataService sysLookupDataService,
            ISysLookupCategoryService sysLookupCategoryService,
            ISysDepartmentCatagoryService sysDepartmentCatagoryService,
            ISysGroupService sysGroupService,
            ISysScreenPermissionService sysScreenPermissionService,
            ISysNotificationService sysNotificationService,
            ISysPropertyService sysPropertyService,
            ISysPropertyValueService sysPropertyValueService,
            ISysScreenPropertyService sysScreenPropertyService,
            ISysScreenPermissionPropertyService sysScreenPermissionPropertyService,
            ISysCustomerTypeService sysCustomerTypeService,
            ISysCustomerGroupAccountService sysCustomerGroupAccountService,
            ISysLicenseService sysLicenseService,
            ISysFavMenuService sysFavMenuService,
            ISysFileService sysFileService,

            IInvestBranchService investBranchService,
            ISysCurrencyService sysCurrencyService,
            ISysExchangeRateService sysExchangeRateService,
            ISysCustomerBranchService sysCustomerBranchService,
            ISysCitesService sysCitesService,
            ISysCustomerCoTypeService sysCustomerCoTypeService,
            ISysPoliciesProcedureService sysPoliciesProcedureService,
            ISysVatGroupService sysVatGroupService,
            ISysTemplateService sysTemplateService,
            ISysFormService sysFormService,
            ISysCustomerFileService sysCustomerFileService,
            ISysCustomerContactService sysCustomerContactService,

            ISysScreenInstalledService sysScreenInstalledService,

            IInvestEmployeeService investEmployeeService,
            ISysUserLogTimeService sysUserLogTimeService,
            ISysVersionService sysVersionService,
            ISysScreenWorkflowService sysScreenWorkflowService,
            ISysDynamicAttributeService sysDynamicAttributeService,
            IMonthDayService monthDayService,
            ISysUserService sysUserService,
            ISysActivityLogService sysActivityLogService,
            ISysMailServerService sysMailServerService,

            ISysCountryService sysCountryService,

            ISysNotificationsMangService sysNotificationsMangService,
            ISysPackagesPropertyValueService sysPackagesPropertyValueService,
            IPasswordEncryptionService passwordEncryptionService
            )
        {
            this.sysNotificationsSettingService = sysNotificationsSettingService;
            this.sysSystemService = sysSystemService;
            this.sysScreenService = sysScreenService;
            this.sysAnnouncementService = sysAnnouncementService;
            this.sysLookupDataService = sysLookupDataService;
            this.sysLookupCategoryService = sysLookupCategoryService;
            this.sysDepartmentCatagoryService = sysDepartmentCatagoryService;
            this.sysGroupService = sysGroupService;
            this.sysScreenPermissionService = sysScreenPermissionService;
            this.sysNotificationService = sysNotificationService;
            this.sysPropertyService = sysPropertyService;
            this.sysPropertyValueService = sysPropertyValueService;
            this.sysScreenPropertyService = sysScreenPropertyService;
            this.sysScreenPermissionPropertyService = sysScreenPermissionPropertyService;

            this.sysCustomerTypeService = sysCustomerTypeService;
            this.sysCustomerGroupAccountService = sysCustomerGroupAccountService;
            this.sysLicenseService = sysLicenseService;
            this.sysFavMenuService = sysFavMenuService;
            this.sysFileService = sysFileService;

            this.investBranchService = investBranchService;

            this.sysCurrencyService = sysCurrencyService;
            this.sysExchangeRateService = sysExchangeRateService;
            this.sysCustomerBranchService = sysCustomerBranchService;
            this.sysCitesService = sysCitesService;

            this.sysCustomerCoTypeService = sysCustomerCoTypeService;

            this.sysPoliciesProcedureService = sysPoliciesProcedureService;
            this.sysVatGroupService = sysVatGroupService;

            this.sysTemplateService = sysTemplateService;
            this.sysFormService = sysFormService;
            this.sysCustomerFileService = sysCustomerFileService;
            this.sysCustomerContactService = sysCustomerContactService;

            this.sysScreenInstalledService = sysScreenInstalledService;

            this.investEmployeeService = investEmployeeService;
            this.sysUserLogTimeService = sysUserLogTimeService;
            this.sysVersionService = sysVersionService;
            this.sysScreenWorkflowService = sysScreenWorkflowService;

            this.sysDynamicAttributeService = sysDynamicAttributeService;
            this.monthDayService = monthDayService;

            this.sysUserService = sysUserService;
            this.sysActivityLogService = sysActivityLogService;
            this.sysMailServerService = sysMailServerService;

            this.sysCountryService = sysCountryService;

            this.sysNotificationsMangService = sysNotificationsMangService;
            this.sysPackagesPropertyValueService = sysPackagesPropertyValueService;
            this.passwordEncryptionService = passwordEncryptionService;
        }
        public ISysSystemService SysSystemService => sysSystemService;

        public ISysScreenService SysScreenService => sysScreenService;
        public ISysAnnouncementService SysAnnouncementService => sysAnnouncementService;
        public ISysLookupCategoryService SysLookupCategoryService => sysLookupCategoryService;
        public ISysLookupDataService SysLookupDataService => sysLookupDataService;
        public ISysDepartmentCatagoryService SysDepartmentCatagoryService => sysDepartmentCatagoryService;

        public ISysScreenPermissionService SysScreenPermissionService => sysScreenPermissionService;

        public ISysGroupService SysGroupService => sysGroupService;
        public ISysNotificationService SysNotificationService => sysNotificationService;
        public ISysPropertyService SysPropertyService => sysPropertyService;
        public ISysPropertyValueService SysPropertyValueService => sysPropertyValueService;
        public ISysScreenPropertyService SysScreenPropertyService => sysScreenPropertyService;
        public ISysScreenPermissionPropertyService SysScreenPermissionPropertyService => sysScreenPermissionPropertyService;

        public ISysCustomerTypeService SysCustomerTypeService => sysCustomerTypeService;
        public ISysCustomerGroupAccountService SysCustomerGroupAccountService => sysCustomerGroupAccountService;
        public ISysLicenseService SysLicenseService => sysLicenseService;
        public ISysFavMenuService SysFavMenuService => sysFavMenuService;
        public ISysFileService SysFileService => sysFileService;

        public IInvestBranchService InvestBranchService => investBranchService;

        public ISysCurrencyService SysCurrencyService => sysCurrencyService;
        public ISysExchangeRateService SysExchangeRateService => sysExchangeRateService;
        public ISysCitesService SysCitesService => sysCitesService;

        public ISysCustomerBranchService SysCustomerBranchService => sysCustomerBranchService;
        public ISysCustomerCoTypeService SysCustomerCoTypeService => sysCustomerCoTypeService;

        public ISysPoliciesProcedureService SysPoliciesProcedureService => sysPoliciesProcedureService;
        public ISysVatGroupService SysVatGroupService => sysVatGroupService;

        public ISysTemplateService SysTemplateService => sysTemplateService;
        public ISysFormService SysFormService => sysFormService;
        public ISysCustomerFileService SysCustomerFileService => sysCustomerFileService;
        public ISysCustomerContactService SysCustomerContactService => sysCustomerContactService;

        public ISysScreenInstalledService SysScreenInstalledService => sysScreenInstalledService;

        public IInvestEmployeeService InvestEmployeeService => investEmployeeService;
        public ISysUserLogTimeService SysUserLogTimeService => sysUserLogTimeService;
        public ISysVersionService SysVersionService => sysVersionService;
        public ISysScreenWorkflowService SysScreenWorkflowService => sysScreenWorkflowService;

        public ISysDynamicAttributeService SysDynamicAttributeService => sysDynamicAttributeService;

        public IMonthDayService MonthDayService => monthDayService;

        public ISysUserService SysUserService => sysUserService;


        public ISysNotificationsSettingService SysNotificationsSettingService => sysNotificationsSettingService;

        public ISysActivityLogService SysActivityLogService => sysActivityLogService;
        public ISysMailServerService SysMailServerService => sysMailServerService;

        public ISysCountryService SysCountryService => sysCountryService;


        public ISysNotificationsMangService SysNotificationsMangService => sysNotificationsMangService;
        public ISysPackagesPropertyValueService SysPackagesPropertyValueService => sysPackagesPropertyValueService;
        public IPasswordEncryptionService PasswordEncryptionService => passwordEncryptionService;
    }
}
