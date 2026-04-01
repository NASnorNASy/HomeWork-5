using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Password.DTOs
{
    public class RegisterDto
    {
        [Required(ErrorMessage = "You must enter email")]
        [EmailAddress]
        public string Email { get; set; }
        [Required(ErrorMessage = "You must enter password")]
        [PasswordPropertyText]
        public string Password { get; set; }
    }
}
