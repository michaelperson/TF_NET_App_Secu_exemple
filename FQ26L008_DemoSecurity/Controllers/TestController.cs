using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Runtime.InteropServices;
using System.Security.Claims;

namespace FQ26L008_DemoSecurity.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class TestController : ControllerBase
    {
        [HttpGet]
        [Authorize(Roles ="Guest, Admin")]
        public IActionResult Get()
        {
            //if (!User.Identities.First().IsAuthenticated) return Unauthorized();
            //if(User.Claims.Count(c=>c.Type== ClaimTypes.Role && c.Value=="Guest")<=0) return Forbid();
            // User
            return Ok(new { Message = "Ça marche!" });
        }
    }
}
