using Logix.Application.Common;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IRepositories.WH;

namespace Logix.Infrastructure.Repositories
{
    public class WHRepositoryManager(IWhUnitRepository whUnitRepository,
        IUnitOfWork unitOfWork,
        IWhInventoryRepository whInventoryRepository,
        IWhCloseInventoryRepository whCloseInvRepository,
        IWhInventoriesDetailRepository whInvDetailRepository,
        IWhInventoriesMasterRepository whInvMasterRepository,
        IWhInventoriesStatusRepository whInvStatusRepository,
        IWhInventoriesTransactionsTypeRepository whInvTransTypeRepository,
        IWhInventorySectionRepository whInvSectionRepository,
        IWhInventorySectionsEmpRepository whInvSectionsEmpRepository,
        IWhItemsInventoryRepository whItemsInvRepository
        ) : IWHRepositoryManager
    {

        #region Fields
        private readonly IWhUnitRepository _whUnitRepository = whUnitRepository;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IWhInventoryRepository _whInventoryRepository = whInventoryRepository;
        private readonly IWhCloseInventoryRepository _whCloseInvRepository = whCloseInvRepository;
        private readonly IWhInventoriesDetailRepository _whInvDetailRepository = whInvDetailRepository;
        private readonly IWhInventoriesMasterRepository _whInvMasterRepository = whInvMasterRepository;
        private readonly IWhInventoriesStatusRepository _whInvStatusRepository = whInvStatusRepository;
        private readonly IWhInventoriesTransactionsTypeRepository _whInvTransTypeRepository = whInvTransTypeRepository;
        private readonly IWhInventorySectionRepository _whInvSectionRepository = whInvSectionRepository;
        private readonly IWhInventorySectionsEmpRepository _whInvSectionsEmpRepository = whInvSectionsEmpRepository;
        private readonly IWhItemsInventoryRepository _whItemsInvRepository = whItemsInvRepository;

        #endregion
        public IWhUnitRepository WhUnitRepository => _whUnitRepository;
        public IUnitOfWork UnitOfWork => _unitOfWork;
        public IWhInventoryRepository WhInventoryRepository => _whInventoryRepository;
        public IWhCloseInventoryRepository WhCloseInvRepository => _whCloseInvRepository;
        public IWhInventoriesDetailRepository IWhInvDetailRepository => _whInvDetailRepository;
        public IWhInventoriesMasterRepository WhInvMasterRepository => _whInvMasterRepository;
        public IWhInventoriesStatusRepository WhInvStatusRepository =>  _whInvStatusRepository;
        public IWhInventoriesTransactionsTypeRepository WhInvTransTypeRepository => _whInvTransTypeRepository;
        public IWhInventorySectionRepository WhInvSectionRepository => _whInvSectionRepository;
        public IWhInventorySectionsEmpRepository WhInvSectionsEmpRepository => _whInvSectionsEmpRepository;
        public IWhItemsInventoryRepository WhItemsInvRepository => _whItemsInvRepository;

    }
}
