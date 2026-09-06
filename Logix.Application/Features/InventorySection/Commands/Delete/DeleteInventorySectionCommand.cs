using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Logix.Application.Wrapper;
using MediatR;

namespace Logix.Application.Features.InventorySection.InventorySection.Commands.Delete
{
    public class DeleteInventorySectionCommand : IRequest<IResult>
    {

        public long Id { get; set; }
        public DeleteInventorySectionCommand(long id)
        {
            Id = id;
        }
    }
}
