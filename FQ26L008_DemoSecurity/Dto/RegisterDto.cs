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
        public string Email { get; set; } = null!;
        [Required]
        [StringLength(20, MinimumLength = 8)]
        public string Passwd { get; set; } = null!;
    }
}
