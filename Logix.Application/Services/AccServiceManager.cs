using Logix.Application.Interfaces.IServices;
using Logix.Application.Interfaces.IServices.ACC;

namespace Logix.Application.Services
{
    public class AccServiceManager : IAccServiceManager
    {
        private readonly IAccAccountService accAccountService;
        private readonly IAccPeriodsService accPeriodsService;
        private readonly IAccFinancialYearService accFinancialYearService;
        private readonly IAccFacilityService accFacilityService;
        private readonly IAccDashboardService accDashboardService;
        private readonly IAccCostCenterService accCostCenterService;
        private readonly IAccAccountsSubHelpeVwService accAccountsSubHelpeVwService;
        private readonly IAccCostCenteHelpVwService accCostCenteHelpVwService;
        private readonly IAccAccountsLevelService accAccountsLevelService;
        private readonly IAccCertificateSettingService accCertificateSettingService;
        private readonly IAccJournalMasterStatusService accJournalMasterStatusService;
        private readonly IAccSettlementScheduleSevic accSettlementScheduleSevic;
        private readonly IAccReconciliationService accReconciliationService;
        private readonly IAccReceivablesPayablesTransactionService accReceivablesPayablesTransactionService;
        public AccServiceManager(
            IAccAccountService accAccountService,
             IAccPeriodsService accPeriodsService,
             IAccFinancialYearService accFinancialYearService,
             IAccDashboardService accDashboardService,
             IAccCostCenterService accCostCenterService,
            IAccFacilityService accFacilityService,
            IAccAccountsSubHelpeVwService accAccountsSubHelpeVwService,
            IAccCostCenteHelpVwService accCostCenteHelpVwService,
            IAccAccountsLevelService accAccountsLevelService,
            IAccCertificateSettingService accCertificateSettingService,
            IAccJournalMasterStatusService accJournalMasterStatusService,
            IAccSettlementScheduleSevic accSettlementScheduleSevic,
            IAccReconciliationService accReconciliationService,
            IAccReceivablesPayablesTransactionService accReceivablesPayablesTransactionService

            )
        {
            this.accAccountService = accAccountService;
            this.accAccountService = accAccountService;
            this.accPeriodsService = accPeriodsService;
            this.accFinancialYearService = accFinancialYearService;
            this.accFacilityService = accFacilityService;
            this.accDashboardService = accDashboardService;
            this.accCostCenterService = accCostCenterService;
            this.accAccountsSubHelpeVwService = accAccountsSubHelpeVwService;
            this.accCostCenteHelpVwService = accCostCenteHelpVwService;
            this.accAccountsLevelService = accAccountsLevelService;
            this.accCertificateSettingService = accCertificateSettingService;
            this.accJournalMasterStatusService = accJournalMasterStatusService;
            this.accSettlementScheduleSevic = accSettlementScheduleSevic;
            this.accReconciliationService = accReconciliationService;
            this.accReceivablesPayablesTransactionService = accReceivablesPayablesTransactionService;
        }

        public IAccAccountService AccAccountService => accAccountService;


        public IAccPeriodsService AccPeriodsService => accPeriodsService;

        public IAccFinancialYearService AccFinancialYearService => accFinancialYearService;
        public IAccFacilityService AccFacilityService => accFacilityService;
        public IAccDashboardService AccDashboardService => accDashboardService;
        public IAccCostCenterService AccCostCenterService => accCostCenterService;
        public IAccAccountsSubHelpeVwService AccAccountsSubHelpeVwService => accAccountsSubHelpeVwService;
        public IAccCostCenteHelpVwService AccCostCenteHelpVwService => accCostCenteHelpVwService;
        public IAccAccountsLevelService AccAccountsLevelService => accAccountsLevelService;

        public IAccCertificateSettingService AccCertificateSettingService => accCertificateSettingService;
        public IAccJournalMasterStatusService AccJournalMasterStatusService => accJournalMasterStatusService;
        public IAccSettlementScheduleSevic AccSettlementScheduleSevic => accSettlementScheduleSevic;
        public IAccReconciliationService AccReconciliationService => accReconciliationService;
        public IAccReceivablesPayablesTransactionService AccReceivablesPayablesTransactionService => accReceivablesPayablesTransactionService;
    }
}
