using BStorm.Tools.CommandQuerySeparation.Dispatching;
using BStorm.Tools.CommandQuerySeparation.Results;
using FQ26L008_DemoSecurity.Domains.Commands;
using FQ26L008_DemoSecurity.Domains.Entities;
using FQ26L008_DemoSecurity.Domains.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Runtime.InteropServices;
using System.Security.Claims;

namespace FQ26L008_DemoSecurity.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class TestController(IDispatcher dispatcher, ILogger<AuthController> logger) : ControllerBase
    {
        private readonly IDispatcher _dispatcher = dispatcher;
        private readonly ILogger _logger = logger;


        [HttpGet]
        [Authorize(Roles ="Guest, Admin", Policy = "RequireAppKey")]

        public IActionResult Get()
        {             
            return Ok(new { Message = "Ça marche!" });
        }

        [HttpGet("{email}")]
        [Authorize(Policy ="HasRolePolicy")]
        public IActionResult GetProfile(string email)
        {
            if(email!= User.Claims.FirstOrDefault(c=>c.Type== ClaimTypes.Email)?.Value)
            {
                return Unauthorized();
            }
            CqsResult<Utilisateur?> result = _dispatcher.Dispatch<Utilisateur?>(new ProfileQuery(email));

            if (result.IsFailure)
                return BadRequest(new { Message = result.ErrorMessage });

            return Ok(result.Content);
        }
    }
}
