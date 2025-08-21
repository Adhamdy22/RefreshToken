using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace RefreshToken.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class SecureController : ControllerBase
    {
        [HttpGet("GetData")]
        public IActionResult GetData()
        {
            return new JsonResult("Hello from secured controller");
        }

        [HttpGet("PingPong")]
        
        public IActionResult Ping()
        {
            return Ok("pong");
        }
    }
}
