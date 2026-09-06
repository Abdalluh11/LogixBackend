using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.WH;
using Logix.Application.Features.UnitMeasure.Commands;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Localization;
using Logix.Application.Wrapper;
using MediatR;

namespace Logix.Application.Features.Inventory.Commands
{
    public class AddInventoryCommandHandler(
    IMapper mapper,
    IWHServiceManager wHServiceManager,
    ILocalizationService localize)
    : HandlerBase(localize, mapper),
      IRequestHandler<AddInventoryCommand, IResult<WhInventoryDto>>
    {

        public async Task<IResult<WhInventoryDto>> Handle(AddInventoryCommand request, CancellationToken cancellationToken)
        {
            try
            {
                return (request == null)
                    ? await Result<WhInventoryDto>.FailAsync(
                        _localize.Get(CommonResourcesKeys.NO_DATA_FOUND),
                        404)
                    : await wHServiceManager.WHInventoryService.Add(request);
            }
            catch (Exception ex)
            {
                return Result<WhInventoryDto>.Fail(
                    ex.Message,
                    500);
            }

        }
    }
}
