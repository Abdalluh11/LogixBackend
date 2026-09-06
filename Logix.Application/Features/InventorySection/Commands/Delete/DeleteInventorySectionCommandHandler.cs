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

namespace Logix.Application.Features.InventorySection.InventorySection.Commands.Delete
{
    public class DeleteInventorySectionCommandHandler(
                IMapper mapper,
               IWHServiceManager wHServiceManager,
                ILocalizationService localize)
                : HandlerBase(localize, mapper),
                  IRequestHandler<DeleteInventorySectionCommand, IResult>
    {

        

        public async Task<IResult> Handle(DeleteInventorySectionCommand request, CancellationToken cancellationToken)
        {
            try
            {
                return request.Id <= 0
                    ? await Result.FailAsync(
                        _localize.Get(WHResourcesKeys.INVALID_INV_SEC_Id),
                        400)
                    : await wHServiceManager.WhInvSectionService.Remove(request.Id);
            }
            catch (Exception ex)
            {
                return await Result.FailAsync(
                    ex.Message,
                    500);
            }
        }
    }
}
