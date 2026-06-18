using BStorm.Tools.CommandQuerySeparation.Dispatching;
using BStorm.Tools.CommandQuerySeparation.Results;
using FQ26L008_DemoSecurity.Domains.Commands;
using FQ26L008_DemoSecurity.Domains.Entities;
using FQ26L008_DemoSecurity.Domains.Queries;
using FQ26L008_DemoSecurity.Domains.Security;
using FQ26L008_DemoSecurity.Dto;
using FQ26L008_DemoSecurity.Tools;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace FQ26L008_DemoSecurity.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController(IDispatcher dispatcher, ILogger<AuthController> logger, IOptions<JwtSettings> jwtOption) : ControllerBase
    {
        private readonly IDispatcher _dispatcher = dispatcher;
        private readonly ILogger _logger = logger;
        //private readonly  JwtSettings _jwtOption = jwtOption.Value;
        private readonly IOptions<JwtSettings> _jwtOption = jwtOption;
        

        [HttpPost("register")]
        public IActionResult Register(RegisterDto dto)
        {
            if(!ModelState.IsValid)
            {
                _logger.LogCritical("Le modèle n'est pas valide c'est une cata");
                return new BadRequestObjectResult(ModelState);
            }


            CqsResult result = _dispatcher.Dispatch(new RegisterCommand(dto.Nom, dto.Prenom, dto.Email, dto.Passwd.Hash()));

            if (result.IsFailure)
            {
                _logger.LogWarning("Zorro");
                return BadRequest(new { Message = result.ErrorMessage });
            }

            return NoContent();
        }

        [HttpPost("login")]
        public IActionResult Login(LoginDto dto)
        {
            CqsResult<Utilisateur> result = _dispatcher.Dispatch(new LoginQuery(dto.Email, dto.Passwd.Hash()));

            _logger.LogInformation($"new hash of {dto.Passwd.Hash().Length}");

            if (result.IsFailure)
                return BadRequest(new { Message = result.ErrorMessage });

            result.Content.Token = new Tools.JwtHelper(_jwtOption).GenerateJwtToken(dto.Email,"Guest");
            return Ok(result.Content);
        }
    }
}
