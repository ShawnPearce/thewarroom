namespace TheWarRoomApp.Models
{
    // What the menu tells a coach about playbook changes
    public class ApprovalNoticesDto
    {
        // For the head coach: the changes that are waiting for a decision
        public int WaitingForDecision { get; set; }

        // For the coach who made them: the changes the head coach rejected that the coach has not opened yet
        public int SentBack { get; set; }
    }
}
