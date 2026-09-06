using Logix.Application.DTOs.WH;
using Logix.Domain.WH;

namespace Logix.Application.Interfaces.IServices.WH
{
    public interface IWhInventoryService : IGenericQueryService<WhInventoryDto, WhInventoriesVw>, IGenericWriteService<WhInventoryDto, WhInventoryEditDto>
    {
    }
}
