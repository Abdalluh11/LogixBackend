using Logix.Application.Wrapper;
using MediatR;


namespace Logix.Application.Features.UnitMeasure.Commands
{
    public class DeleteUnitOfMeasureCommand : IRequest<IResult>
    {

        public long Id { get; set; }
        public DeleteUnitOfMeasureCommand(long id)
        {
            Id = id;
        }
    }
}
