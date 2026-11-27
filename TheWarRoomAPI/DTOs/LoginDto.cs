using System.ComponentModel.DataAnnotations;

namespace TheWarRoomAPI.DTOs
{
    // The email and password sent to sign in
    public class LoginDto
    {
        // Almost always an email address. Its form is not checked, because the marker's sign-in
        // is a plain user name (see ProfessorAccount); a name nobody has simply fails to sign in.
        [Required(ErrorMessage = "Email is required.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required.")]
        public string Password { get; set; } = string.Empty;
    }
}
