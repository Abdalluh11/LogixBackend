
using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.WH;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Localization;
using Logix.Application.Wrapper;
using MediatR;

namespace Logix.Application.Features.Inventory.Commands
{
    public class UpdateInventoryCommandHandler(
    IMapper mapper,
    IWHServiceManager wHServiceManager,
    ILocalizationService localize)
    : HandlerBase(localize, mapper),
      IRequestHandler<UpdateInventoryCommand, IResult<WhInventoryEditDto>>
    {

        public async Task<IResult<WhInventoryEditDto>> Handle(UpdateInventoryCommand request, CancellationToken cancellationToken)
        {
            try
            {
                return request == null
                    ? await Result<WhInventoryEditDto>.FailAsync(
                        _localize.Get(CommonResourcesKeys.NO_DATA_FOUND),
                        404)
                    : request.Id <= 0
                    ? await Result<WhInventoryEditDto>.FailAsync(
                        _localize.Get(WHResourcesKeys.INVALID_INVENTORY_Id),
                        400)
                    : await wHServiceManager.WHInventoryService.Update(request);
            }
            catch (Exception ex)
            {
                return Result<WhInventoryEditDto>.Fail(
                    ex.Message,
                    500);
            }
        }
    }
}
