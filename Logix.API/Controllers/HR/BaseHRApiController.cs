using Logix.API.Helpers;
using Microsoft.AspNetCore.Mvc;

namespace Logix.API.Controllers.HR
{
    [Route($"api/{ApiConfig.ApiVersion}/Acc/[controller]")]
    [ApiController]
    public abstract class BaseHRApiController : ControllerBase
    {

    }
}
