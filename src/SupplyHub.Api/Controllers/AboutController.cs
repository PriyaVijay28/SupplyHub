using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace SupplyHub.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AboutController : ControllerBase
    {
         private readonly IWebHostEnvironment _env;

        // ASP.NET Core calls this constructor and passes IWebHostEnvironment in (dependency injection)
        public AboutController(IWebHostEnvironment env)
        {
            _env = env;
        }

        [HttpGet]   // GET /api/about
        public IActionResult Get()
        {
            return Ok(new
            {
                App = "SupplyHub",
                Environment = _env.EnvironmentName,
                ServerTimeUtc = DateTime.UtcNow
            });
    }
}
}
