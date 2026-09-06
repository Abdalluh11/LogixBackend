
using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.WH;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Localization;
using Logix.Application.Wrapper;
using MediatR;

namespace Logix.Application.Features.UnitMeasure.Queries
{
    public class GetAllUnitOfMeasureQueryHandler(
    IMapper mapper,
    IWHServiceManager wHServiceManager,
    ILocalizationService localize)
    : HandlerBase(localize, mapper),
       IRequestHandler<GetAllInventorySectionQuery, IResult<List<WhUnitDto>>>
    {
        public async Task<IResult<List<WhUnitDto>>> Handle(GetAllInventorySectionQuery request, CancellationToken cancellationToken)
        {
            var result = await wHServiceManager.WHUnitService.GetAll();

            if (!result.Succeeded)
                return await Result<List<WhUnitDto>>.FailAsync(
                    result.Status?.message ?? _localize.Get(CommonResourcesKeys.WORNG),
                    result.Status?.code ?? 500);

            return await Result<List<WhUnitDto>>.SuccessAsync(
                result.Data.ToList(),
                _localize.Get(CommonResourcesKeys.RECORDS_RETRIEVED),
                200);
        }
    }
}
