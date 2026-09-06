using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Logix.Application.DTOs.WH;
using Logix.Application.Wrapper;
using MediatR;

namespace Logix.Application.Features.Inventory.Commands
{
    public class UpdateInventoryCommand : WhInventoryEditDto, IRequest<IResult<WhInventoryEditDto>>
    {

    }
}
