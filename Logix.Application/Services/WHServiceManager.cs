using Logix.Application.Interfaces.IServices;
using Logix.Application.Interfaces.IServices.WH;

namespace Logix.Application.Services
{
    public class WHServiceManager(IWhUnitService whUnitservice,
        IWhInventoryService whInventoryService,
        IWhCloseInventoryService whCloseInvService,
        IWhInventoriesDetailService whInvDetailService,
        IWhInventoriesMasterService whInvMasterService,
        IWhInventoriesStatusService whInvStatusService,
        IWhInventoriesTransactionsTypeService whInvTransTypeService,
        IWhInventorySectionService whInvSectionService,
        IWhInventorySectionsEmpService whInvSectionsEmpService,
        IWhItemsInventoryService whItemsInvService) : IWHServiceManager
    {

        //private readonly IWhCloseInventoryService _whCloseInvService = whCloseInvService;
        //private readonly IWhInventoriesDetailService _whInvDetailService = whInvDetailService;
        //private readonly IWhInventoriesMasterService _whInvMasterService = whInvMasterService;
        //private readonly IWhInventoriesStatusService _whInvStatusService = whInvStatusService;
        //private readonly IWhInventoriesTransactionsTypeService _whInvTransTypeService = whInvTransTypeService;
        //private readonly IWhInventorySectionService _whInvSectionService = whInvSectionService;
        //private readonly IWhInventorySectionsEmpService _whInvSectionsEmpService = whInvSectionsEmpService;
        //private readonly IWhItemsInventoryService _whItemsInvService = whItemsInvService;

        public IWhUnitService WHUnitService => whUnitservice;
        public IWhInventoryService WHInventoryService  => whInventoryService;
        public IWhCloseInventoryService WhCloseInvService => whCloseInvService ;
        public IWhInventoriesDetailService IWhInvDetailService => whInvDetailService;
        public IWhInventoriesMasterService WhInvMasterService => whInvMasterService;
        public IWhInventoriesStatusService WhInvStatusService => whInvStatusService;
        public IWhInventoriesTransactionsTypeService WhInvTransTypeService => whInvTransTypeService;
        public IWhInventorySectionService WhInvSectionService => whInvSectionService;
        public IWhInventorySectionsEmpService WhInvSectionsEmpService => whInvSectionsEmpService;
        public IWhItemsInventoryService WhItemsInvService => whItemsInvService;
    }
}
