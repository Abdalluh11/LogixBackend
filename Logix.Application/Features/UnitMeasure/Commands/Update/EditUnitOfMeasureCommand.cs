
using Logix.Application.DTOs.WH;
using Logix.Application.Wrapper;
using MediatR;


namespace Logix.Application.Features.UnitMeasure.Commands
{
    public class EditUnitOfMeasureCommand : WhInventorySectionEditDto, IRequest<IResult<WhInventorySectionEditDto>>
    {

    }
}
