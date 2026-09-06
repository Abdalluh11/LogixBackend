
using AutoMapper;
using Logix.Application.Common;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Localization;
using Logix.Application.Wrapper;
using Logix.Domain.WH;
using MediatR;

namespace Logix.Application.Features.Inventory.Queries
{
    public class GetInventoryByIdQueryHandler(
    IMapper mapper,
    IWHServiceManager wHServiceManager,
    ILocalizationService localize)
    : HandlerBase(localize, mapper),
      IRequestHandler<GetInventoryByIdQuery, IResult<WhInventoriesVw>>
    {
        public async Task<IResult<WhInventoriesVw>> Handle(GetInventoryByIdQuery request, CancellationToken cancellationToken)
        {
            if (request.Id == 0)
            {
                return await Result<WhInventoriesVw>.FailAsync(
                    _localize.Get(WHResourcesKeys.INVALID_INVENTORY_Id),
                    400);
            }
            try
            {
                IResult<WhInventoriesVw> result = await wHServiceManager.WHInventoryService.GetOneVW(x => x.Id.Equals(request.Id));

                return !result.Succeeded
                    ? await Result<WhInventoriesVw>.FailAsync(
                        result.Status?.message ?? _localize.Get(CommonResourcesKeys.WORNG),
                        result.Status?.code ?? 500)
                    : result.Data == null
                    ? await Result<WhInventoriesVw>.FailAsync(
                        _localize.Get(WHResourcesKeys.INVENTORY_NOT_FOUND),
                        404)
                    : await Result<WhInventoriesVw>.SuccessAsync(
                    result.Data,
                     _localize.Get(CommonResourcesKeys.RECORDS_RETRIEVED),
                    200);
            }
            catch (Exception ex)
            {
                return await Result<WhInventoriesVw>.FailAsync(
                    ex.Message,
                    500);
            }
        }
    }
}
