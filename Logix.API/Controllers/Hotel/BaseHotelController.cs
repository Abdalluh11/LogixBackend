using Logix.API.Helpers;
using Microsoft.AspNetCore.Mvc;

namespace Logix.API.Controllers.Hotel
{
    [Route($"api/{ApiConfig.ApiVersion}/Hot/[controller]")]
    [ApiController]
    public abstract class BaseHotelController : ControllerBase
    {
    }
}
