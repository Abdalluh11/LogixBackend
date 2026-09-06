
using AutoMapper;
using Logix.Application.Common;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Localization;
using Logix.Application.Wrapper;
using Logix.Domain.WH;
using MediatR;

namespace Logix.Application.Features.InventorySection.Queries
{
    public class GetByIdInventorySectionQueryHandler(
    IMapper mapper,
    IWHServiceManager wHServiceManager,
    ILocalizationService localize)
    : HandlerBase(localize, mapper),
      IRequestHandler<GetByIdInventorySectionQuery, IResult<WhInventorySectionsVw>>
    {
    
        public async Task<IResult<WhInventorySectionsVw>> Handle(GetByIdInventorySectionQuery request, CancellationToken cancellationToken)
        {
            if (request.Id == 0)
            {
                return await Result<WhInventorySectionsVw>.FailAsync(
                    _localize.Get(WHResourcesKeys.INVALID_INV_SEC_Id),
                    400);
            }
            try
            {
                IResult<WhInventorySectionsVw> result = await wHServiceManager.WhInvSectionService.GetOneVW(x => x.Id.Equals(request.Id));

                return !result.Succeeded
                    ? await Result<WhInventorySectionsVw>.FailAsync(
                        result.Status?.message ?? _localize.Get(CommonResourcesKeys.WORNG),
                        result.Status?.code ?? 500)
                    : result.Data == null
                    ? await Result<WhInventorySectionsVw>.FailAsync(
                        _localize.Get(WHResourcesKeys.INVENTORY_NOT_FOUND),
                        404)
                    : await Result<WhInventorySectionsVw>.SuccessAsync(
                    result.Data,
                     _localize.Get(CommonResourcesKeys.RECORDS_RETRIEVED),
                    200);
            }
            catch (Exception ex)
            {
                return await Result<WhInventorySectionsVw>.FailAsync(
                    ex.Message,
                    500);
            }
        }
    }
}
