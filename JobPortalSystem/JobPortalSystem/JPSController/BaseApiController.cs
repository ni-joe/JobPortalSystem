using Microsoft.AspNetCore.Mvc;

namespace JobPortalSystem.JPSController
{
    [Route("api/v1")]
    public   abstract class BaseApiController<T>: ControllerBase
    {
    }
}
