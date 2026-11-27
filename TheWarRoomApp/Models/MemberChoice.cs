namespace TheWarRoomApp.Models
{
    // One choice in a list of checkboxes: a coach, a player or a group, ticked when it is chosen
    public class MemberChoice
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        // A short note next to the name, for example a role or the player's other groups
        public string Detail { get; set; } = string.Empty;

        public bool IsSelected { get; set; }
    }
}
