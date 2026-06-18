using BStorm.Tools.CommandQuerySeparation.Commands;
using BStorm.Tools.CommandQuerySeparation.Results;
using BStorm.Tools.Database;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using System.Data.Common;

namespace FQ26L008_DemoSecurity.Domains.Commands
{
    public class RegisterCommand(string nom, string prenom, string email, byte[] passwd) 
        : ICommandDefinition
    {
        public string Nom { get; } = nom;
        public string Prenom { get; } = prenom;
        public string Email { get; } = email;
        public byte[] Passwd { get; } = passwd;
    }

    public class RegisterCommandHandler : ICommandHandler<RegisterCommand>
    {
        private readonly DbConnection _dbConnection;

        public RegisterCommandHandler(DbConnection dbConnection)
        {
            _dbConnection = dbConnection; 
            _dbConnection.Open();
        }

        public CqsResult Execute(RegisterCommand command)
        {
            try
            {
                _dbConnection.ExecuteNonQuery("AppUser.CSP_Register", true, command);
                return CqsResult.Success();
            }
            catch (Exception ex)
            {
                return ex;                
            }
        }
    }
}
