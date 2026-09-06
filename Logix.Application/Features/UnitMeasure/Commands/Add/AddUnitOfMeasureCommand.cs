using Logix.Application.DTOs.WH;
using Logix.Application.Wrapper;
using MediatR;
//using Logix.Application.Features.Authorization.Quaries.Results;


namespace Logix.Application.Features.UnitMeasure.Commands
{
    public class AddUnitOfMeasureCommand : WhUnitDto, IRequest<IResult<WhUnitDto>>
    {


    }
}
