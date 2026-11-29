using System.ComponentModel.DataAnnotations;
using System.ComponentModel;
namespace IdentityCoreDemo.ViewModel
{
    public class ForgotPasswordViewModel
    {
        [DisplayName("Email Adderss")]
        [EmailAddress]
        public string Email { get; set; }
    }
}
