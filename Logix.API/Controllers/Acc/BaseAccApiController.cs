using Logix.API.Helpers;
using Microsoft.AspNetCore.Mvc;

namespace Logix.API.Controllers.Acc
{
    [Route($"api/{ApiConfig.ApiVersion}/Acc/[controller]")]
    [ApiController]
    public abstract class BaseAccApiController : ControllerBase
    {

    }
}
