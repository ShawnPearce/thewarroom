using System.ComponentModel.DataAnnotations;

namespace TheWarRoomAPI.DTOs
{
    // What a coach sends to add or rename a team on film
    public class SaveScoutedTeamDto
    {
        [Required(ErrorMessage = "Team name is required.")]
        [StringLength(100, ErrorMessage = "Team name can't exceed 100 characters.")]
        public string Name { get; set; } = string.Empty;
    }
}
