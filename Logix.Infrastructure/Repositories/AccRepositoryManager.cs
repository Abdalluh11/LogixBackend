using Logix.Application.Common;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IRepositories.ACC;
namespace Logix.Infrastructure.Repositories
{


    public class AccRepositoryManager : IAccRepositoryManager
    {
        public AccRepositoryManager(
            IAccAccountRepository accAccountRepository,
            IAccFinancialYearRepository accFinancialYearRepository,
            IUnitOfWork unitOfWork,
             IAccFacilityRepository accFacilityRepository,
             IAccPeriodsRepository accPeriodsRepository,
             IAccCostCenterRepository accCostCenterRepository,
             IAccAccountsLevelRepository accAccountsLevelRepository,
             IAccAccountsSubHelpeVwRepository accAccountsSubHelpeVwRepository,
             IAccCertificateSettingRepository accCertificateSettingRepository,
             IAccJournalMasterStatusRepository accJournalMasterStatusRepository,
             IAccSettlementScheduleRepository accSettlementScheduleRepository,
             IAccReconciliationRepository accReconciliationRepository,
             IAccReceivablesPayablesTransactionRepository accReceivablesPayablesTransactionRepository
            //IAccReceivablesPayablesTransactionRepository accReceivablesPayablesTransactionRepository
            )
        {
            AccAccountRepository = accAccountRepository;
            AccFinancialYearRepository = accFinancialYearRepository;
            UnitOfWork = unitOfWork;
            AccFacilityRepository = accFacilityRepository;
            AccPeriodsRepository = accPeriodsRepository;
            AccCostCenterRepository = accCostCenterRepository;
            AccCostCenterRepository = accCostCenterRepository;

            AccAccountsLevelRepository = accAccountsLevelRepository;
            AccAccountsSubHelpeVwRepository = accAccountsSubHelpeVwRepository;
            AccCertificateSettingRepository = accCertificateSettingRepository;
            AccJournalMasterStatusRepository = accJournalMasterStatusRepository;
            AccSettlementScheduleRepository = accSettlementScheduleRepository;
            AccReconciliationRepository = accReconciliationRepository;
            AccReceivablesPayablesTransactionRepository = accReceivablesPayablesTransactionRepository;
            //    this.AccReceivablesPayablesTransactionRepository = accReceivablesPayablesTransactionRepository;
        }

        public IAccAccountRepository AccAccountRepository { get; }
        public IAccPeriodsRepository AccPeriodsRepository { get; }
        public IAccFinancialYearRepository AccFinancialYearRepository { get; }
        public IAccFacilityRepository AccFacilityRepository { get; }
        public IUnitOfWork UnitOfWork { get; }
        public IAccCostCenterRepository AccCostCenterRepository { get; }

        public IAccAccountsLevelRepository AccAccountsLevelRepository { get; }
        public IAccAccountsSubHelpeVwRepository AccAccountsSubHelpeVwRepository { get; }

        public IAccCertificateSettingRepository AccCertificateSettingRepository { get; }
        public IAccJournalMasterStatusRepository AccJournalMasterStatusRepository { get; }

        public IAccSettlementScheduleRepository AccSettlementScheduleRepository { get; }
        public IAccReconciliationRepository AccReconciliationRepository { get; }
        public IAccReceivablesPayablesTransactionRepository AccReceivablesPayablesTransactionRepository { get; }

    }
}
