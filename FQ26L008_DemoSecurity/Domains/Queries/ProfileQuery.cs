using BStorm.Tools.CommandQuerySeparation.Commands;
using BStorm.Tools.CommandQuerySeparation.Results;
using System.Data.Common;
using BStorm.Tools.Database;
using Microsoft.IdentityModel.Tokens;
using FQ26L008_DemoSecurity.Domains.Entities;
using System.Data;
using BStorm.Tools.CommandQuerySeparation.Queries;

namespace FQ26L008_DemoSecurity.Domains.Queries
{
    public class ProfileQuery(string email)
        : IQueryDefinition<Utilisateur?>
    {        
          public string Email { get; } = email;
          
    }

    public class ProfileQueryHandler : IQueryHandler<ProfileQuery,Utilisateur?>
    {
        private readonly DbConnection _dbConnection;

        public ProfileQueryHandler(DbConnection dbConnection)
        {
            _dbConnection = dbConnection;
            _dbConnection.Open();
        }

        public CqsResult<Utilisateur?> Execute(ProfileQuery command)
        {
            try
            {
                Utilisateur? u = _dbConnection.ExecuteReader<Utilisateur>($"Select Nom, Prenom, email FROM Utilisateur where email = '{command.Email}'", hydrateUser
                    ).FirstOrDefault();
                return CqsResult<Utilisateur?>.Success(u);
            }
            catch (Exception)
            {
                throw ;
            }
        }

        private Utilisateur hydrateUser(IDataRecord record)
        { 
            string Nom = record["Nom"] == DBNull.Value ? "" : record["Nom"].ToString() ?? "";
            string Prenom = record["Prenom"] == DBNull.Value ? "" : record["Prenom"].ToString() ?? "";
            string Email = record["Email"] == DBNull.Value ? "" : record["Email"].ToString() ?? "";


            return new Utilisateur(0, Nom, Prenom,Email);
        }
    }
}
