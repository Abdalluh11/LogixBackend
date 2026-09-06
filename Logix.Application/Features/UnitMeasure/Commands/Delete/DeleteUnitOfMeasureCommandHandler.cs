using AutoMapper;
using Logix.Application.Common;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Localization;
using Logix.Application.Wrapper;
using MediatR;

namespace Logix.Application.Features.UnitMeasure.Commands
{
    public class DeleteUnitOfMeasureCommandHandler(
                IMapper mapper,
               IWHServiceManager wHServiceManager,
                ILocalizationService localize )
                : HandlerBase(localize, mapper),
                  IRequestHandler<DeleteUnitOfMeasureCommand, IResult>
    {

        public async Task<IResult> Handle(DeleteUnitOfMeasureCommand request, CancellationToken cancellationToken)
        {
            try
            {
                return request.Id <= 0
                    ? Result.Fail(
                        _localize.Get(WHResourcesKeys.INVALID_UNIT_Id),
                        400)
                    : await wHServiceManager.WHUnitService.Remove(request.Id);
            }
            catch (Exception ex)
            {
                return Result.Fail(
                    ex.Message,
                    500);
            }
        }
    }
}
