namespace TheWarRoomApp.Models
{
    // The attendance sheet of one event: every player with what has been recorded for them so far
    public class AttendanceSheetDto
    {
        public ScheduledEventDto Event { get; set; } = new ScheduledEventDto();

        // Whether the head coach has attendance tracking switched on for the team
        public bool TrackingEnabled { get; set; }

        // True when the current user may record attendance for this event right now
        public bool CanRecord { get; set; }

        // When CanRecord is false, the reason in words
        public string? CannotRecordReason { get; set; }

        public List<AttendanceRowDto> Rows { get; set; } = new List<AttendanceRowDto>();
    }
}
