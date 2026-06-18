using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace FQ26L008_DemoSecurity.Validation
{
    /// <summary>
    /// Validation personnalisée d'une adresse e-mail.
    /// Usage sur un DTO : [Email] public string Email { get; set; }
    /// </summary>
    /// <remarks>
    /// On hérite de <see cref="ValidationAttribute"/> et on redéfinit <c>IsValid</c>.
    /// AttributeUsage limite l'attribut aux propriétés/champs et interdit la répétition.
    /// </remarks>
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false)]
    public sealed class EmailAttribute : ValidationAttribute
    {
        // Regex compilée une seule fois (statique) pour la performance.
        // Volontairement simple : un format "texte@texte.tld" raisonnable.
        private static readonly Regex _emailRegex = new(
            @"^[^@\s]+@[^@\s]+\.[^@\s]{2,}$",
            RegexOptions.Compiled | RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

        public EmailAttribute()
        {
            // Message par défaut ; surchargé si on précise ErrorMessage sur l'attribut.
            ErrorMessage = "L'adresse e-mail « {0} » n'est pas valide.";
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            // null / vide : on laisse [Required] gérer l'obligation. Ici on ne valide
            // QUE le format. Séparer les responsabilités évite les messages contradictoires.
            if (value is null || value is string s && string.IsNullOrWhiteSpace(s))
                return ValidationResult.Success;

            // L'attribut ne s'applique qu'à des chaînes.
            if (value is not string email)
                return new ValidationResult("Le champ doit être une chaîne de caractères.");

            if (!_emailRegex.IsMatch(email))
            {
                // FormatErrorMessage applique le message (avec {0} = nom du champ) ;
                // MemberNames permet à l'UI/ModelState de cibler le bon champ.
                string message = FormatErrorMessage(validationContext.DisplayName);
                return new ValidationResult(message, [validationContext.MemberName!]);
            }

            return ValidationResult.Success;
        }
    }
}
