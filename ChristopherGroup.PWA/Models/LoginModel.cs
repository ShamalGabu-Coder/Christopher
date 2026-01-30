using System.ComponentModel.DataAnnotations;

namespace ChristopherGroup.PWA.Models
{
    public class LoginModel
    {

        [Required(ErrorMessage = "This field is required.")]
        //[EmailAddress(ErrorMessage = "Enter the valid email address.")]
        public string UserName { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public string Password { get; set; }
        public string ErrorMessage { get; set; } = null!;
        public string Token { get; set; }
    }
    public class LoginSuccessModel : LoginModel
    {
        public string Message { get; set; } = null!;
    }
    public class TokenModel
    {
        public string Token { get; set; }
    }
}
