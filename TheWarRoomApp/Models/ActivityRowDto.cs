namespace TheWarRoomApp.Models
{
    // One player's row in the week's report
    public class ActivityRowDto : StudyTimeDto
    {
        public int PlayerId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public int? JerseyNumber { get; set; }
        public List<string> Groups { get; set; } = new List<string>();
    }
}
