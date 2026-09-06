using Logix.Application.DTOs.WH;
using Logix.Application.Wrapper;
using MediatR;

namespace Logix.Application.Features.UnitMeasure.Queries
{
    public class GetUnitOfMeasureByIdQuery : IRequest<IResult<WhUnitDto>>
    {
        public long Id { get; set; }
        public GetUnitOfMeasureByIdQuery(long id)
        {
            Id = id;
        }
    }
}
