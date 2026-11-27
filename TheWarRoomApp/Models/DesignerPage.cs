namespace TheWarRoomApp.Models
{
    // What the designer page shows around the drawing: its heading, the links at the top, and what the user may do
    public class DesignerPage
    {
        public string Heading { get; set; } = string.Empty;

        // A formation has players only; a play adds routes, blocks, motion and text
        public bool IsFormation { get; set; }

        public TeamUnit Unit { get; set; }

        // False means the change is sent to the head coach instead of going live
        public bool CanPublish { get; set; }

        // True when a change that is already waiting for approval is being redrawn
        public bool IsRevision { get; set; }

        // True when a change the head coach rejected is being redrawn to be sent again.
        // The page then shows what the head coach said about it.
        public bool IsResubmission { get; set; }
        public string? Feedback { get; set; }
        public string? FeedbackFrom { get; set; }
        public DateTime? FeedbackAt { get; set; }

        // The links at the top of the page, from the playbook down to what is being drawn
        public List<PageLink> Trail { get; set; } = new List<PageLink>();

        // Where the Cancel link goes
        public string CancelUrl { get; set; } = string.Empty;

        // Changing a formation: where "Save as new formation" posts to
        public string? SaveAsNewUrl { get; set; }

        // A new formation: the playbook it goes into, and the formations it can be started from
        public int? NewFormationPlaybookId { get; set; }
        public int? StartFrom { get; set; }
        public List<FormationSummaryDto> StartingPoints { get; set; } = new List<FormationSummaryDto>();
    }
}
