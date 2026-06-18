using FQ26L008_DemoSecurity.Domains.Entities;
using System.Data;

namespace FQ26L008_DemoSecurity.Domains.Mappers
{
    internal static class Mappers
    {
        extension(IDataRecord record)
        {
            internal Utilisateur ToUtilisateur()
            {
                return new Utilisateur((int)record["Id"], (string)record["Nom"], (string)record["Prenom"], (string)record["Email"]);
            }
        }
    }
}
