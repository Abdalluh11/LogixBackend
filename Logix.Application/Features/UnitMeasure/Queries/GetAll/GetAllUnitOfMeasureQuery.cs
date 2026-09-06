using Logix.Application.DTOs.WH;
using Logix.Application.Wrapper;
using MediatR;

namespace Logix.Application.Features.UnitMeasure.Queries
{
    public class GetAllInventorySectionQuery
       : IRequest<IResult<List<WhUnitDto>>>
    {

    }
}
