using TheWarRoomAPI.Models;

namespace TheWarRoomAPI.DTOs
{
    // One practice, game or meeting on the team's schedule
    public class ScheduledEventDto
    {
        public int Id { get; set; }
        public EventType EventType { get; set; }
        public string Title { get; set; } = string.Empty;
        public DateOnly EventDate { get; set; }
        public TimeOnly StartTime { get; set; }
        public TimeOnly? EndTime { get; set; }
        public string Location { get; set; } = string.Empty;
        public string? Notes { get; set; }

        // How many players have attendance recorded for this event
        public int AttendanceCount { get; set; }

        // True when the current user may change or delete the event, so the page can show the right links
        public bool CanEdit { get; set; }
    }
}
