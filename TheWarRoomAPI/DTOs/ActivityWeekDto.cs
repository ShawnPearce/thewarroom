namespace TheWarRoomAPI.DTOs
{
    // One week of a player's activity
    public class ActivityWeekDto : StudyTimeDto
    {
        public DateOnly WeekStart { get; set; }
    }
}
