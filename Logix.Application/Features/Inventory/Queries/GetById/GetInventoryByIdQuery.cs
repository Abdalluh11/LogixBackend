using Logix.Domain.WH;
using Logix.Application.Wrapper;
using MediatR;

namespace Logix.Application.Features.Inventory.Queries
{
    public class GetInventoryByIdQuery : IRequest<IResult<WhInventoriesVw>>
    {
        public long Id { get; set; }
        public GetInventoryByIdQuery(long id)
        {
            Id = id;
        }
    }
}
