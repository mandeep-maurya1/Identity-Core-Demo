using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace IdentityCoreDemo.ViewModel
{
    public class LoginViewModel
    {
        [EmailAddress(ErrorMessage="Enter Valid Email")]
        public string Email { get; set; }
        [DataType(DataType.Password)]
        public string Password { get; set; }
        [DisplayName ("Remember Me")]
        public bool RememberMe { get; set; }
    }
}
