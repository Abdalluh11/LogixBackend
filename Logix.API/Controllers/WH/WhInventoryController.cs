using Logix.Application.Features.Inventory.Commands;
using Logix.Application.Features.Inventory.Queries;
using Logix.Application.Features.InventorySection.Queries;
using Logix.Application.Features.UnitMeasure.Queries;
using Logix.Domain.AppMetaData;
using Microsoft.AspNetCore.Mvc;
namespace Logix.API.Controllers.WH
{
    public class WhInventoryController : BaseWHApiController
    {

        [HttpGet(Router.WH.InventoryRoute.AllInventories)]
        public async Task<IActionResult> GetVWs()
        {
            var result = await Mediator.Send(
                new GetInventoriesQuery());
            return NewResult(result);
        }

        [HttpGet(Router.WH.InventoryRoute.GetInventoryById)]
        public async Task<IActionResult> GetById(long id)
        {
            var result = await Mediator.Send(
                new GetInventoryByIdQuery(id));

            return NewResult(result);
        }

        [HttpPost(Router.WH.InventoryRoute.Create)]
        public async Task<IActionResult> Add([FromBody] AddInventoryCommand command)
        {
            var result = await Mediator.Send(command);
            return NewResult(result);
        }

        [HttpPut(Router.WH.InventoryRoute.Edit)]
        public async Task<IActionResult> Update([FromBody] UpdateInventoryCommand command)
        {
            var result = await Mediator.Send(command);
            return NewResult(result);
        }

        [HttpDelete(Router.WH.InventoryRoute.Delete)]
        public async Task<IActionResult> Delete(long id)
        {
            var result = await Mediator.Send(new DeleteInventoryCommand(id));
            return NewResult(result);
        }
       
        /// Inventory Sections
       
        [HttpGet(Router.WH.InventoryRoute.AllInvSection)]
        public async Task<IActionResult> GetInventorySecVWs()
        {
            var result = await Mediator.Send(
                new GetAllInventorySectionQuery());
            return NewResult(result);
        }

        [HttpGet(Router.WH.InventoryRoute.GetInvSectionById)]
        public async Task<IActionResult> GetInventorySecById(long id)
        {
            var result = await Mediator.Send(
                new GetByIdInventorySectionQuery(id));

            return NewResult(result);
        }

    }
}
