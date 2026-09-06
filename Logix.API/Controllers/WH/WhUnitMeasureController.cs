using Logix.Application.Features.UnitMeasure.Commands;
using Logix.Application.Features.UnitMeasure.Queries;
using Logix.Domain.AppMetaData;
using Microsoft.AspNetCore.Mvc;

namespace Logix.API.Controllers.WH
{
    public class WhUnitMeasureController : BaseWHApiController
    {

        [HttpGet(Router.WH.UnitMeasureRoute.AllUnits)]
        public async Task<IActionResult> GetAll()
        {
            var result = await Mediator.Send(
                new GetAllInventorySectionQuery());
            return NewResult(result);
        }


        [HttpGet(Router.WH.UnitMeasureRoute.GetUnitById)]
        public async Task<IActionResult> GetById(long id)
        {
            var result = await Mediator.Send(
                new GetUnitOfMeasureByIdQuery(id));

            return NewResult(result);
        }


        [HttpPost(Router.WH.UnitMeasureRoute.Create)]
        public async Task<IActionResult> Add([FromBody] AddUnitOfMeasureCommand command)
        {
            var result = await Mediator.Send(command);
            return NewResult(result);
        }


        [HttpPut(Router.WH.UnitMeasureRoute.Edit)]
        public async Task<IActionResult> Update([FromBody] EditUnitOfMeasureCommand command)
        {
            var result = await Mediator.Send(command);
            return NewResult(result);
        }
        [HttpDelete(Router.WH.UnitMeasureRoute.Delete)]
        public async Task<IActionResult> Delete(long id)
        {
            var result = await Mediator.Send(new DeleteUnitOfMeasureCommand(id));
            return NewResult(result);
        }
    }
}
