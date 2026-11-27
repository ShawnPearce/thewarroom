namespace TheWarRoomApp.Models
{
    // A request with everything needed to compare before and after
    public class ApprovalRequestDetailDto : ApprovalRequestDto
    {
        // For a play: the formation it belongs to
        public string? FormationName { get; set; }

        // "Before": the approved content the change would replace (or did replace). Empty for a new formation.
        // For a new play it is the formation the play is drawn on.
        public string? BeforeName { get; set; }
        public string? BeforeJson { get; set; }
        public string? BeforeNotes { get; set; }

        // "After": what is proposed. Empty for a delete.
        public string? ProposedJson { get; set; }
        public string? ProposedNotes { get; set; }

        // For a request that was sent again: the head coach's decision on the request it was made from
        public string? EarlierReviewNote { get; set; }
        public string? EarlierReviewedBy { get; set; }
        public DateTime? EarlierReviewedAt { get; set; }

        // True when the current user may publish in this playbook, so that a change they hand in goes live at once
        public bool CanPublish { get; set; }
    }
}
