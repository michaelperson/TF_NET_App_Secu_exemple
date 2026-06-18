using FQ26L008_DemoSecurity.Tools;
using FQ26L008_DemoSecurity.Validation;
using System.ComponentModel.DataAnnotations;

namespace FQ26L008_DemoSecurity.Dto
{
    public class RegisterDto
    {
        [Required]
        [StringLength(50, MinimumLength = 1)]
        public string Nom { get; set; } = null!;
        [Required]
        [StringLength(50, MinimumLength = 1)]
        public string Prenom { get; set; } = null!;
        [Required]
        [EmailAddress]
        [CustomValidation(typeof(MyEmailValidator), nameof(EmailValidator.ValidateEmail))]
        public string Email { get; set; } = null!;
        [Required]
        [StringLength(20, MinimumLength = 8)]
        [RegularExpression(pattern: "^(?=.*[A-Z])(?=.*\\d)(?=.*[!@#$%^&*(),.?\":{}|<>]).{8,20}$", ErrorMessage = "le mot de passe doit être de 8 à 20 caractères et doit contenir minimum 1 majuscule, 1 chiffre et 1 caractère spécial ")]
        public string Passwd { get; set; } = null!;
    }
}
