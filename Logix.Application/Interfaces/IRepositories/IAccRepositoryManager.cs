using Logix.Application.Common;
using Logix.Application.Interfaces.IRepositories.ACC;

namespace Logix.Application.Interfaces.IRepositories
{
    public interface IAccRepositoryManager
    {
        IAccAccountRepository AccAccountRepository { get; }
        IAccPeriodsRepository AccPeriodsRepository { get; }
        IAccFinancialYearRepository AccFinancialYearRepository { get; }
        IAccCostCenterRepository AccCostCenterRepository { get; }
        IAccFacilityRepository AccFacilityRepository { get; }
        IAccAccountsLevelRepository AccAccountsLevelRepository { get; }
        IAccAccountsSubHelpeVwRepository AccAccountsSubHelpeVwRepository { get; }
        IUnitOfWork UnitOfWork { get; }
        IAccCertificateSettingRepository AccCertificateSettingRepository { get; }
        IAccJournalMasterStatusRepository AccJournalMasterStatusRepository { get; }

        IAccSettlementScheduleRepository AccSettlementScheduleRepository { get; }

        IAccReconciliationRepository AccReconciliationRepository { get; }
        IAccReceivablesPayablesTransactionRepository AccReceivablesPayablesTransactionRepository { get; }
    }
}
