using System.ComponentModel.DataAnnotations;

namespace IdentityCoreDemo.ViewModel
{
    public class ResetPasswordViewModel
    {
        [EmailAddress(ErrorMessage ="Enter your register email..")]
        public string Email { get; set; }
        [Required]
        public string Token { get; set; }
        [DataType(DataType.Password)]
        [Required(ErrorMessage ="Please enter new password")]
        public string Password { get; set; }
        [Compare ("Password" , ErrorMessage = "Password Not Match")]
        [DataType(DataType.Password)]
        public string ConfirmPassword { get; set; }
    }
}
