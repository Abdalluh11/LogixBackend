using Logix.Application.Wrapper;
using Logix.Domain.WH;
using MediatR;

namespace Logix.Application.Features.Inventory.Queries
{
    public class GetInventoriesQuery : IRequest<IResult<List<WhInventoriesVw>>>
    {
    }
}
