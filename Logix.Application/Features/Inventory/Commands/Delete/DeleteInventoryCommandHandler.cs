using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Logix.Application.Common;
using Logix.Application.Features.UnitMeasure.Commands;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Localization;
using Logix.Application.Wrapper;
using MediatR;

namespace Logix.Application.Features.Inventory.Commands
{
    public class DeleteInventoryCommandHandler(
                IMapper mapper,
               IWHServiceManager wHServiceManager,
                ILocalizationService localize)
                : HandlerBase(localize, mapper),
                  IRequestHandler<DeleteInventoryCommand, IResult>
    {

        public async Task<IResult> Handle(DeleteInventoryCommand request, CancellationToken cancellationToken)
        {
            try
            {
                return request.Id <= 0
                    ? Result.Fail(
                        _localize.Get(WHResourcesKeys.INVALID_INVENTORY_Id),
                        400)
                    : await wHServiceManager.WHUnitService.Remove(request.Id);
            }
            catch (Exception ex)
            {
                return Result.Fail(
                    ex.Message,
                    500);
            }
        }
    }
}
