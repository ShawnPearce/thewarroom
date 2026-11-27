using TheWarRoomAPI.Models;

namespace TheWarRoomAPI.DTOs
{
    // One player's entry on the sheet a coach saves
    public class AttendanceEntryDto
    {
        public int PlayerId { get; set; }

        // Leaving the status empty removes what was recorded for the player
        public AttendanceStatus? Status { get; set; }
    }
}
