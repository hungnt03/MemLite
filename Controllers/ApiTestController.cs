using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MemLite.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ApiTestController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get() => Ok("API is working!");
    }
}
