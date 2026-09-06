
using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.WH;

using Logix.Application.Interfaces.IServices;
using Logix.Application.Localization;
using Logix.Application.Wrapper;
using MediatR;

namespace Logix.Application.Features.UnitMeasure.Queries
{
    public class GetUnitOfMeasureByIdQueryHandler(
    IMapper mapper,
    IWHServiceManager wHServiceManager,
    ILocalizationService localize)
    : HandlerBase(localize, mapper),
      IRequestHandler<GetUnitOfMeasureByIdQuery, IResult<WhUnitDto>>
    {
        public async Task<IResult<WhUnitDto>> Handle(GetUnitOfMeasureByIdQuery request, CancellationToken cancellationToken)
        {
            if (request.Id == 0)
            {
                return await Result<WhUnitDto>.FailAsync(
                     _localize.Get(WHResourcesKeys.INVALID_UNIT_Id),
                    400);
            }
            try
            {
                var result = await wHServiceManager.WHUnitService.GetById(request.Id);

                if (!result.Succeeded)
                {
                    return await Result<WhUnitDto>.FailAsync(
                        result.Status?.message ?? _localize.Get(CommonResourcesKeys.WORNG) ,
                        result.Status?.code ?? 500);
                }

                if (result.Data == null)
                {
                    return await Result<WhUnitDto>.FailAsync(
                        _localize.Get(WHResourcesKeys.UNIT_NOT_FOUND),
                        404);
                }

                return await Result<WhUnitDto>.SuccessAsync(
                    result.Data,
                   _localize.Get(CommonResourcesKeys.RECORDS_RETRIEVED),
                    200);
            }
            catch (Exception ex)
            {
                return await Result<WhUnitDto>.FailAsync(
                    ex.Message,
                    500);
            }
        }
    }
}
