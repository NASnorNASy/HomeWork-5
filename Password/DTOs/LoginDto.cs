using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace Password.DTOs
{
    public class LoginDto
    {
        [Required(ErrorMessage = "You must enter email")]
        [EmailAddress]
        public string Email { get; set; }
        [Required(ErrorMessage = "You must enter password")]
        [PasswordPropertyText]
        public string Password { get; set; }
    }
}
