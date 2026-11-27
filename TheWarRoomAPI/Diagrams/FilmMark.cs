namespace TheWarRoomAPI.Diagrams
{
    // One arrow or one piece of text. Positions are parts of the picture:
    // 0 is its left or top edge and 1 its right or bottom edge, whatever size the video is shown at.
    public class FilmMark
    {
        // "arrow" or "text"
        public string Type { get; set; } = "arrow";

        // An arrow runs from (X1, Y1) to its head at (X2, Y2). A text is centred on (X1, Y1).
        public double X1 { get; set; }
        public double Y1 { get; set; }
        public double X2 { get; set; }
        public double Y2 { get; set; }

        // For a text
        public string? Text { get; set; }

        // "yellow", "red" or "white"
        public string Colour { get; set; } = "yellow";
    }
}
