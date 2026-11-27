namespace TheWarRoomApp.Models
{
    // What a coach sends when saving an attendance sheet
    public class RecordAttendanceDto
    {
        public List<AttendanceEntryDto> Entries { get; set; } = new List<AttendanceEntryDto>();
    }
}
