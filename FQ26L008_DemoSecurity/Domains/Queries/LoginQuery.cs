using BStorm.Tools.CommandQuerySeparation.Commands;
using BStorm.Tools.CommandQuerySeparation.Queries;
using BStorm.Tools.CommandQuerySeparation.Results;
using BStorm.Tools.Database;
using FQ26L008_DemoSecurity.Domains.Commands;
using FQ26L008_DemoSecurity.Domains.Entities;
using FQ26L008_DemoSecurity.Domains.Mappers;
using System.Data.Common;

namespace FQ26L008_DemoSecurity.Domains.Queries
{
    public class LoginQuery(string email, byte[] passwd) : IQueryDefinition<Utilisateur>
    {
        public string Email { get; } = email;
        public byte[] Passwd { get; } = passwd;
    }

    public class LoginQueryHandler : IQueryHandler<LoginQuery, Utilisateur>
    {
        private readonly DbConnection _dbConnection;

        public LoginQueryHandler(DbConnection dbConnection)
        {
            _dbConnection = dbConnection;
            _dbConnection.Open();
        }

        public CqsResult<Utilisateur> Execute(LoginQuery query)
        {
            try
            {
                Utilisateur? utilisateur = _dbConnection.ExecuteReader("AppUser.CSP_Login", r => r.ToUtilisateur(), true, query).SingleOrDefault();

                if(utilisateur is null)
                {
                    return Error.Create("User not found");
                }

                return CqsResult<Utilisateur>.Success(utilisateur);
            }
            catch (Exception ex)
            {
                return Error.Create(ex.Message);
            }
        }
    }
}
