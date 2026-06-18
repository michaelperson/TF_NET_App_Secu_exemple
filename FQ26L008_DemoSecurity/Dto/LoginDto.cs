using System.ComponentModel.DataAnnotations;

namespace FQ26L008_DemoSecurity.Dto
{
    public class LoginDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = null!;
        [Required]
        [StringLength(20, MinimumLength = 8)]
        public string Passwd { get; set; } = null!;
    }
}
