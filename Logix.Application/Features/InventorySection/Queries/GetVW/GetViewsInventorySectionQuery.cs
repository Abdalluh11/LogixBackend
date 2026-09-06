
using Logix.Application.DTOs.WH;
using Logix.Application.Wrapper;
using Logix.Domain.WH;
using MediatR;

namespace Logix.Application.Features.InventorySection.Queries
{
    public class GetViewsInventorySectionQuery : IRequest<IResult<List<WhInventorySectionsVw>>>
    {

    }
}
