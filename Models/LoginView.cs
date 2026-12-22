using System.ComponentModel.DataAnnotations;

namespace MercPass2.Models
{
    public class LoginView
    {
        [Required ]
        [EmailAddress]
        public string? Email { get; set; }
        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }
        [Required]
        [Compare("Password")]
        public string? ComfirmPassword { get; set; }
        public bool RememberMe { get; set; }
    }
}
