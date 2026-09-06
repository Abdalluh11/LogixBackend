using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Logix.Application.DTOs.WH;
using Logix.Application.Wrapper;
using MediatR;

namespace Logix.Application.Features.InventorySection.Commands.Update
{
    public class UpdateInventorySectionCommand : WhInventorySectionEditDto, IRequest<IResult<WhInventorySectionEditDto>>
    {
    }
}
