
using Logix.Application.Wrapper;
using MediatR;

namespace Logix.Application.Features.Inventory.Commands
{
    public class DeleteInventoryCommand : IRequest<IResult>
    {

        public long Id { get; set; }
        public DeleteInventoryCommand(long id)
        {
            Id = id;
        }
    }
}
