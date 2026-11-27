namespace TheWarRoomAPI.Diagrams
{
    // Something drawn on a diagram that is not a player. Only text for now.
    public class DiagramDrawing
    {
        public string Id { get; set; } = string.Empty;

        // Only "text" for now
        public string Type { get; set; } = "text";

        public double X { get; set; }
        public double Y { get; set; }
        public string Text { get; set; } = string.Empty;
    }
}
