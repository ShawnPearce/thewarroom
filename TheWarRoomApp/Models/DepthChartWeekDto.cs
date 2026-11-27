namespace TheWarRoomApp.Models
{
    // One week that has a depth chart
    public class DepthChartWeekDto
    {
        public int Id { get; set; }

        // The Monday of the week
        public DateOnly WeekStartDate { get; set; }

        public string? Label { get; set; }
    }
}
