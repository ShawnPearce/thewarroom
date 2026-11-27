using TheWarRoomAPI.Models;

namespace TheWarRoomAPI.DTOs
{
    // One player's row on the attendance sheet
    public class AttendanceRowDto
    {
        public int PlayerId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public int? JerseyNumber { get; set; }

        // Empty when nothing has been recorded for the player yet
        public AttendanceStatus? Status { get; set; }

        public string? RecordedBy { get; set; }
        public DateTime? RecordedAt { get; set; }
    }
}
