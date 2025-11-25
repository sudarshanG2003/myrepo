using System.ComponentModel.DataAnnotations;

namespace NetCoreMVCApp.Models
{
    public class Register
    {
        [Required(ErrorMessage = "UserName Name is Required")]
        [MinLength(5,ErrorMessage ="Username  at least 5 char")]
        public string UserName { get; set; }

        [Required(ErrorMessage = "PassWord Must Be Required")]
        [MinLength(8, ErrorMessage = "Password must be  at least 8 Char")]
        public string Password { get; set; }

        [Required(ErrorMessage = "Password Name is Required")]
        [Compare("Password",ErrorMessage ="Password not match")]
        public string ConfirmPassword { get; set; }

    }
}
