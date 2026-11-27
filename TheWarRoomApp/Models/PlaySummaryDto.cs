namespace TheWarRoomApp.Models
{
    // A play as a row in its formation
    public class PlaySummaryDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string DiagramJson { get; set; } = string.Empty;

        // True (for coaches) when a change to this play is waiting for approval
        public bool HasPendingChange { get; set; }
    }
}
