
using AutoMapper;
using Logix.Application.Common;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Localization;
using Logix.Application.Wrapper;
using Logix.Domain.WH;
using MediatR;

namespace Logix.Application.Features.Inventory.Queries
{
    public class GetInventoriesQueryHandler(
    IMapper mapper,
    IWHServiceManager wHServiceManager,
    ILocalizationService localize)
    : HandlerBase(localize, mapper),
      IRequestHandler<GetInventoriesQuery, IResult<List<WhInventoriesVw>>>
    {
        public async Task<IResult<List<WhInventoriesVw>>> Handle(GetInventoriesQuery request, CancellationToken cancellationToken)
        {
            var result = await wHServiceManager.WHInventoryService.GetAllVW();

            if (!result.Succeeded)
            {
                return await Result<List<WhInventoriesVw>>.FailAsync(
                    result.Status?.message ?? _localize.Get(CommonResourcesKeys.WORNG),
                    result.Status?.code ?? 500);
            }

            return await Result<List<WhInventoriesVw>>.SuccessAsync(
                result.Data.ToList(),
                 _localize.Get(CommonResourcesKeys.RECORDS_RETRIEVED),
                200);
        }


    }
}
