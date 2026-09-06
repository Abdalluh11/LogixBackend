
using Logix.Application.Interfaces.IRepositories.WH;
using Logix.Application.Interfaces.IServices.WH;


namespace Logix.Application.Interfaces.IServices
{
    public interface IWHServiceManager
    {
        IWhUnitService WHUnitService { get; }
        IWhInventoryService WHInventoryService { get; }
        IWhCloseInventoryService WhCloseInvService { get; }
        IWhInventoriesDetailService IWhInvDetailService { get; }
        IWhInventoriesMasterService WhInvMasterService { get; }
        IWhInventoriesStatusService WhInvStatusService { get; }
        IWhInventoriesTransactionsTypeService WhInvTransTypeService { get; }
        IWhInventorySectionService WhInvSectionService { get; }
        IWhInventorySectionsEmpService WhInvSectionsEmpService { get; }
        IWhItemsInventoryService WhItemsInvService { get; }

    }
}
