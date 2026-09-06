using Logix.Application.Interfaces.IRepositories.ACC;
using Logix.Application.Interfaces.IRepositories.HR;
using Logix.Application.Interfaces.IServices.ACC;
using Logix.Domain.ACC;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logix.Application.Interfaces.IServices
{
    public interface IAccServiceManager
    {
        
        //IHrHolidayRepository
        IAccAccountService AccAccountService { get; }
        IAccPeriodsService AccPeriodsService { get; }
        IAccFinancialYearService AccFinancialYearService{ get; }
        IAccFacilityService AccFacilityService { get; }
        IAccDashboardService AccDashboardService { get; }
        IAccCostCenterService AccCostCenterService { get; }
        IAccAccountsSubHelpeVwService AccAccountsSubHelpeVwService { get; }
        IAccCostCenteHelpVwService AccCostCenteHelpVwService { get; }
        IAccAccountsLevelService AccAccountsLevelService { get; }
        IAccCertificateSettingService AccCertificateSettingService { get; }
        IAccJournalMasterStatusService AccJournalMasterStatusService { get; }
        IAccSettlementScheduleSevic AccSettlementScheduleSevic { get; }

        IAccReconciliationService AccReconciliationService { get; }

        IAccReceivablesPayablesTransactionService AccReceivablesPayablesTransactionService { get; }

    }
}
