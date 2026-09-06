using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace Logix.API.Base
{
    [ApiController]
    public abstract class AppControllerBase : ControllerBase
    {
        private IMediator? _mediatorInstance;

        protected IMediator Mediator =>
            _mediatorInstance ??=
                HttpContext.RequestServices.GetService<IMediator>()
                ?? throw new InvalidOperationException(
                    "Mediator service not found.");

        //protected ObjectResult NewResult<T>(IResult<T> result)
        //{
        //    var statusCode = GetStatusCode(result);

        //    return statusCode switch
        //    {
        //        HttpStatusCode.OK =>
        //            new OkObjectResult(result),

        //        HttpStatusCode.Created =>
        //            new CreatedResult(string.Empty, result),

        //        HttpStatusCode.Unauthorized =>
        //            new UnauthorizedObjectResult(result),

        //        HttpStatusCode.BadRequest =>
        //            new BadRequestObjectResult(result),

        //        HttpStatusCode.NotFound =>
        //            new NotFoundObjectResult(result),

        //        HttpStatusCode.Accepted =>
        //            new AcceptedResult(string.Empty, result),

        //        HttpStatusCode.UnprocessableEntity =>
        //            new UnprocessableEntityObjectResult(result),

        //        _ =>
        //            new BadRequestObjectResult(result)
        //    };
        //}

        protected ObjectResult NewResult(Logix.Application.Wrapper.IResult result)
        {
            ////var statusCode = result.Status?.code ??
            ////                 (result.Succeeded ? 200 : 400);

            //var statusCode = GetStatusCode(result);

            var statusCode = GetStatusCode(result);

            return statusCode switch
            {
                HttpStatusCode.OK =>
                    new OkObjectResult(result),

                HttpStatusCode.Created =>
                    new CreatedResult(string.Empty, result),

                HttpStatusCode.Unauthorized =>
                    new UnauthorizedObjectResult(result),

                HttpStatusCode.BadRequest =>
                    new BadRequestObjectResult(result),

                HttpStatusCode.NotFound =>
                    new NotFoundObjectResult(result),

                HttpStatusCode.Accepted =>
                    new AcceptedResult(string.Empty, result),

                HttpStatusCode.UnprocessableEntity =>
                    new UnprocessableEntityObjectResult(result),

                _ =>
                    new BadRequestObjectResult(result)
            };



        }


        //private static HttpStatusCode GetStatusCode<T>(
        //        IResult<T> result)
        //    {
        //        if (result.Status?.code is int code &&
        //            Enum.IsDefined(typeof(HttpStatusCode), code))
        //        {
        //            return (HttpStatusCode)code;
        //        }

        //        return result.Succeeded
        //            ? HttpStatusCode.OK
        //            : HttpStatusCode.BadRequest;
        //    }



        private static HttpStatusCode GetStatusCode(
                Logix.Application.Wrapper.IResult result)
        {
            if (result.Status?.code is int code &&
                Enum.IsDefined(typeof(HttpStatusCode), code))
            {
                return (HttpStatusCode)code;
            }

            return result.Succeeded
                ? HttpStatusCode.OK
                : HttpStatusCode.BadRequest;
        }

    }
}

