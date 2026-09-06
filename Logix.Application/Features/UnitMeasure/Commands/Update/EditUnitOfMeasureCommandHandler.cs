using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.WH;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Localization;
using Logix.Application.Services;
using Logix.Application.Wrapper;
using MediatR;

namespace Logix.Application.Features.UnitMeasure.Commands.Update
{
    public class EditUnitOfMeasureCommandHandler(
    IMapper mapper,
    IWHServiceManager wHServiceManager,
    ILocalizationService localize)
    : HandlerBase(localize, mapper),
      IRequestHandler<EditUnitOfMeasureCommand, IResult<WhInventorySectionEditDto>>
    {

        public async Task<IResult<WhInventorySectionEditDto>> Handle(EditUnitOfMeasureCommand request, CancellationToken cancellationToken)
        {
            try
            {
                return request == null
                    ? await Result<WhInventorySectionEditDto>.FailAsync(
                        _localize.Get(CommonResourcesKeys.NO_DATA_FOUND),
                        404)
                    : request.UnitId <= 0
                    ? await Result<WhInventorySectionEditDto>.FailAsync(
                        _localize.Get(WHResourcesKeys.INVALID_UNIT_Id),
                        400)
                    : await wHServiceManager.WHUnitService.Update(request);
            }
            catch (Exception ex)
            {
                return Result<WhInventorySectionEditDto>.Fail(
                    ex.Message,
                    500);
            }
        }
    }
}
