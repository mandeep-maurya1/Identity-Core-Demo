using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace IdentityCoreDemo.ViewModel
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage ="Please Enter Name")]
        public string Name { get; set; }
        [Required(ErrorMessage ="Please Enter Date Of Birth")]
        [DisplayName("Date Of Birth")]
        public DateOnly DateOfBirth { get; set; }
        [EmailAddress(ErrorMessage ="Please Enter Valid Email")]
        public string Email { get; set; }
        [Phone(ErrorMessage = "Please Enter Valid Phone Number")]
        public string Phone { get; set; }
        [Required(ErrorMessage ="Please Enter Password")]
        [DataType(DataType.Password)]
        public string Password { get; set; }
        [Required]
        [Compare("Password",ErrorMessage ="Password does not match")]
        [DisplayName("Confirm Password")]
        [DataType(DataType.Password)]
        public string ConfirmPassword { get; set; }

    }
}
