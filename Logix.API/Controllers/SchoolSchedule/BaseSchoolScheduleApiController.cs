using Logix.API.Helpers;
using Microsoft.AspNetCore.Mvc;

namespace Logix.API.Controllers.SchoolSchedule
{
    [Route($"api/{ApiConfig.ApiVersion}/SchoolSchedule/[controller]")]
    [ApiController]
    public abstract class BaseSchoolScheduleApiController : ControllerBase
    {

    }
}
