using Logix.Application.Common;
using Logix.Application.Interfaces.IRepositories.WH;

namespace Logix.Application.Interfaces.IRepositories
{
    public interface IWHRepositoryManager
    {
        IWhUnitRepository WhUnitRepository { get; }
        IUnitOfWork UnitOfWork { get; }
        IWhInventoryRepository WhInventoryRepository { get; }
        IWhCloseInventoryRepository WhCloseInvRepository { get; }
        IWhInventoriesDetailRepository IWhInvDetailRepository { get; }
        IWhInventoriesMasterRepository WhInvMasterRepository { get; }
        IWhInventoriesStatusRepository WhInvStatusRepository { get; }
        IWhInventoriesTransactionsTypeRepository WhInvTransTypeRepository { get; }
        IWhInventorySectionRepository WhInvSectionRepository { get; }
        IWhInventorySectionsEmpRepository WhInvSectionsEmpRepository { get; }
        IWhItemsInventoryRepository WhItemsInvRepository { get; }

    }
}
