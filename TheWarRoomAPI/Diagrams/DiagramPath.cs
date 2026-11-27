namespace TheWarRoomAPI.Diagrams
{
    // One line drawn from a player, for example a route, a block or a zone
    public class DiagramPath
    {
        // "route", "block" or "motion", and for a defender "rush", "zone" or "man".
        // A zone ends in the area the defender drops to; a man line ends at the player the defender covers.
        public string Kind { get; set; } = "route";

        // Waypoints as [x, y] offsets from the player, so moving the player carries the path along
        public List<double[]> Pts { get; set; } = new List<double[]>();
    }
}
