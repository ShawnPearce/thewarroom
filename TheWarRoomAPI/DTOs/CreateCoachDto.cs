using System.ComponentModel.DataAnnotations;
using TheWarRoomAPI.Models;

namespace TheWarRoomAPI.DTOs
{
    // What the head coach sends to add a coach to the staff
    public class CreateCoachDto
    {
        [Required(ErrorMessage = "First name is required.")]
        [StringLength(50, ErrorMessage = "First name can't exceed 50 characters.")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Last name is required.")]
        [StringLength(50, ErrorMessage = "Last name can't exceed 50 characters.")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Enter a valid email address.")]
        [StringLength(256, ErrorMessage = "Email can't exceed 256 characters.")]
        public string Email { get; set; } = string.Empty;

        // Coordinator or PositionCoach
        public UserRole Role { get; set; }

        // Required when the role is Coordinator
        public TeamUnit? CoordinatorUnit { get; set; }
    }
}
