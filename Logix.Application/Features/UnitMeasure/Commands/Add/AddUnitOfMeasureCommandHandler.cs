using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.WH;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Localization;
using Logix.Application.Wrapper;
using MediatR;

namespace Logix.Application.Features.UnitMeasure.Commands
{
    public class AddUnitOfMeasureCommandHandler(
    IMapper mapper,
    IWHServiceManager wHServiceManager,
    ILocalizationService localize)
    : HandlerBase(localize, mapper),
      IRequestHandler<AddUnitOfMeasureCommand, IResult<WhUnitDto>>
    {

        public async Task<IResult<WhUnitDto>> Handle(
            AddUnitOfMeasureCommand request,
            CancellationToken cancellationToken)
        {
            try
            {
                return (request == null)
                    ? await Result<WhUnitDto>.FailAsync(
                        _localize.Get(CommonResourcesKeys.NO_DATA_FOUND),
                        404)
                    : await wHServiceManager.WHUnitService.Add(request);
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
