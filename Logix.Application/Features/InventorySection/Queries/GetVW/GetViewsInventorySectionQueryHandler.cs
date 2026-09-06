
using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.WH;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Localization;
using Logix.Application.Wrapper;
using Logix.Domain.WH;
using MediatR;

namespace Logix.Application.Features.InventorySection.Queries
{
    public class GetViewsInventorySectionQueryHandler(
    IMapper mapper,
    IWHServiceManager wHServiceManager,
    ILocalizationService localize)
    : HandlerBase(localize, mapper),
       IRequestHandler<GetViewsInventorySectionQuery, IResult<List<WhInventorySectionsVw>>>
    {
        public async Task<IResult<List<WhInventorySectionsVw>>> Handle(GetViewsInventorySectionQuery request, CancellationToken cancellationToken)
        {
            var result = await wHServiceManager.WhInvSectionService.GetAllVW();

            if (!result.Succeeded)
                return await Result<List<WhInventorySectionsVw>>.FailAsync(
                    result.Status?.message ?? _localize.Get(CommonResourcesKeys.WORNG),
                    result.Status?.code ?? 500);

            return await Result<List<WhInventorySectionsVw>>.SuccessAsync(
                result.Data.ToList(),
                _localize.Get(CommonResourcesKeys.RECORDS_RETRIEVED),
                200);
        }
    }
}
