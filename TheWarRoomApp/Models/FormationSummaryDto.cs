namespace TheWarRoomApp.Models
{
    // A formation as a row in its playbook
    public class FormationSummaryDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string DiagramJson { get; set; } = string.Empty;
        public int PlayCount { get; set; }

        // True (for coaches) when a change to this formation is waiting for approval
        public bool HasPendingChange { get; set; }
    }
}
