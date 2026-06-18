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
        private readonly  JwtSettings _jwtOption = jwtOption.Value;

        [HttpPost("register")]
        public IActionResult Register(RegisterDto dto)
        {
            CqsResult result = _dispatcher.Dispatch(new RegisterCommand(dto.Nom, dto.Prenom, dto.Email, dto.Passwd.Hash()));

            if (result.IsFailure)
                return BadRequest(new { Message = result.ErrorMessage });

            return NoContent();
        }

        [HttpPost("login")]
        public IActionResult Login(LoginDto dto)
        {
            CqsResult<Utilisateur> result = _dispatcher.Dispatch(new LoginQuery(dto.Email, dto.Passwd.Hash()));

            _logger.LogInformation($"new hash of {dto.Passwd.Hash().Length}");

            if (result.IsFailure)
                return BadRequest(new { Message = result.ErrorMessage });

            //Générer mon token l'associer au user avant de l'envoyer
            //1- récupérer ma secretkeys
            SymmetricSecurityKey IssuerSigningKey = new SymmetricSecurityKey(
               Encoding.UTF8.GetBytes(_jwtOption.SecretKey)
               );
            SigningCredentials Scredent = new SigningCredentials(IssuerSigningKey, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim("Goût","Violette"),
                new Claim("Role","Guest"),
                new Claim(ClaimTypes.Role,"Guest"),
                new Claim(JwtRegisteredClaimNames.Name,"Emma")
            };

            //Génération
            JwtSecurityToken token = new JwtSecurityToken
               (issuer: _jwtOption.Issuer,
                audience: _jwtOption.Audience,
                claims: claims,
                expires: DateTime.Now.AddMinutes(15),
                signingCredentials: Scredent);
               
            //transformation du token object en un string 
            result.Content.Token = new JwtSecurityTokenHandler().WriteToken(token);
            return Ok(result.Content);
        }
    }
}
