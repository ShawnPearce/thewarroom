namespace TheWarRoomApp.Models
{
    // One week of the team: a row for every player the current user may see
    public class ActivityReportDto
    {
        // The Monday the week starts on
        public DateOnly WeekStart { get; set; }

        public List<ActivityRowDto> Players { get; set; } = new List<ActivityRowDto>();
    }
}
