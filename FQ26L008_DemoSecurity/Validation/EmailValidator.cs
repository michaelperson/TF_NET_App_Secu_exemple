using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace FQ26L008_DemoSecurity.Validation
{
    /// <summary>
    /// Validateur d'e-mail destiné à être branché via l'attribut intégré
    /// [CustomValidation(typeof(EmailValidator), nameof(ValidateEmail))].
    /// </summary>
    public static class EmailValidator
    {
        private static readonly Regex _emailRegex = new(
            @"^[^@\s]+@[^@\s]+\.[^@\s]{2,}$",
            RegexOptions.Compiled | RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

        /// <summary>
        /// Signature IMPOSÉE par CustomValidationAttribute :
        /// - méthode public static
        /// - retourne un ValidationResult
        /// - 1er paramètre = la valeur à valider (ici le type exact : string)
        /// - 2e paramètre (optionnel) = ValidationContext, pour le nom du champ
        /// </summary>
        public static ValidationResult? ValidateEmail(string? email, ValidationContext context)
        {
            // Vide => on laisse [Required] décider. Ici on ne valide QUE le format.
            if (string.IsNullOrWhiteSpace(email))
                return ValidationResult.Success;

            if (!_emailRegex.IsMatch(email))
            {
                return new ValidationResult(
                    $"L'adresse e-mail « {email} » n'est pas valide.",
                    [context.MemberName!]);
            }

            return ValidationResult.Success;
        }
    }
}
