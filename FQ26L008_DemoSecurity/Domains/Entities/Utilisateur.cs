using BStorm.Tools.CommandQuerySeparation.Commands;

namespace FQ26L008_DemoSecurity.Domains.Entities
{
    public class Utilisateur(int id, string nom, string prenom, string email)
    {   
        public int Id { get; } = id;
        public string Nom { get; } = nom;
        public string Prenom { get; } = prenom;
        public string Email { get; } = email;

        public string Token { get; set; } = "";
    }
}
