namespace TheWarRoomApp.Models
{
    // The page where a group's coaches or players are chosen from a list of checkboxes
    public class GroupMembersViewModel
    {
        public int GroupId { get; set; }
        public string GroupName { get; set; } = string.Empty;
        public TeamUnit Unit { get; set; }

        // "Coaches" or "Players": the same page serves both
        public string Kind { get; set; } = string.Empty;

        public List<MemberChoice> Choices { get; set; } = new List<MemberChoice>();
    }
}
