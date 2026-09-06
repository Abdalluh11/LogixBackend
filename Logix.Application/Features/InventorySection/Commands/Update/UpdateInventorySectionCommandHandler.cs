using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.WH;
using Logix.Application.Features.UnitMeasure.Commands;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Localization;
using Logix.Application.Wrapper;
using MediatR;

namespace Logix.Application.Features.InventorySection.Commands.Update
{
    internal class UpdateInventorySectionCommandHandler(
    IMapper mapper,
    IWHServiceManager wHServiceManager,
    ILocalizationService localize)
    : HandlerBase(localize, mapper),
      IRequestHandler<UpdateInventorySectionCommand, IResult<WhInventorySectionEditDto>>
    {

        public async Task<IResult<WhInventorySectionEditDto>> Handle(UpdateInventorySectionCommand request, CancellationToken cancellationToken)
        {
            try
            {
                return request == null
                    ? await Result<WhInventorySectionEditDto>.FailAsync(
                        _localize.Get(CommonResourcesKeys.NO_DATA_FOUND),
                        404)
                    : request.UnitId <= 0
                    ? await Result<WhInventorySectionEditDto>.FailAsync(
                        _localize.Get(WHResourcesKeys.INVALID_INV_SEC_Id),
                        400)
                    : await wHServiceManager.WhInvSectionService.Update(request);
            }
            catch (Exception ex)
            {
                return await Result<WhInventorySectionEditDto>.FailAsync(
                    ex.Message,
                    500);
            }
        }
    }
}
