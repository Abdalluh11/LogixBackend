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

namespace Logix.Application.Features.InventorySection.Commands.Add
{
    public class AddInventorySectionCommandHandler(
    IMapper mapper,
    IWHServiceManager wHServiceManager,
    ILocalizationService localize)
    : HandlerBase(localize, mapper),
      IRequestHandler<AddInventorySectionCommand, IResult<WhInventorySectionDto>>
    {

    

        public async Task<IResult<WhInventorySectionDto>> Handle(AddInventorySectionCommand request, CancellationToken cancellationToken)
        {
            try
            {
                return (request == null)
                    ? await Result<WhInventorySectionDto>.FailAsync(
                        _localize.Get(CommonResourcesKeys.NO_DATA_FOUND),
                        404)
                    : await wHServiceManager.WhInvSectionService.Add(request);
            }
            catch (Exception ex)
            {
                return await Result<WhInventorySectionDto>.FailAsync(
                    ex.Message,
                    500);
            }
        }
    }
}
