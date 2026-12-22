using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;

namespace MercPass2.Models
{
    public class RegisterModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }
        [Required]
        [Compare("Password")]
        public string ComfirmPassword { get; set; }
    }
}
