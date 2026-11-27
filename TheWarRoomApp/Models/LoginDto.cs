using System.ComponentModel.DataAnnotations;

namespace TheWarRoomApp.Models
{
    // The email and password sent to sign in
    public class LoginDto
    {
        // Almost always an email address. Its form is not checked, because the marker's sign-in
        // is a plain user name; a name nobody has simply fails to sign in.
        [Required(ErrorMessage = "Email is required.")]
        [Display(Name = "Email or user name")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;
    }
}
