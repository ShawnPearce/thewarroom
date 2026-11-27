namespace TheWarRoomApp.Models
{
    // One player over the last weeks, newest week first
    public class PlayerActivityDto
    {
        public int PlayerId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public int? JerseyNumber { get; set; }
        public List<string> Groups { get; set; } = new List<string>();

        public List<ActivityWeekDto> Weeks { get; set; } = new List<ActivityWeekDto>();
    }
}
