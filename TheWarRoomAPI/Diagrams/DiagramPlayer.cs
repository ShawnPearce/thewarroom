namespace TheWarRoomAPI.Diagrams
{
    // One player in a diagram: where they line up, and the lines drawn from them
    public class DiagramPlayer
    {
        // Stays the same from the formation to its plays, so two versions can be compared player by player
        public string Id { get; set; } = string.Empty;

        // "own" for the team's players, "opp" for opponents drawn for reference
        public string Team { get; set; } = "own";

        public string Label { get; set; } = string.Empty;

        // "circle", "square" or "triangle"
        public string Shape { get; set; } = "circle";

        public double X { get; set; }
        public double Y { get; set; }

        // The lines drawn from the player: routes, blocks and motion on offence;
        // rushes, zone and man coverage and motion on defence
        public List<DiagramPath> Paths { get; set; } = new List<DiagramPath>();
    }
}
