namespace TheWarRoomAPI.Diagrams
{
    // The drawing of a formation or a play, as it is stored (JSON) and as the browser draws it.
    //
    // Everything is measured in yards:
    //   x  runs across the field from the centre:  -26.67 (left sideline) to +26.67 (right sideline)
    //      on an American field, and -32.5 to +32.5 on the wider Canadian one
    //   y  runs up the field from the line of scrimmage: negative is the offence's backfield, positive is downfield
    //
    // A formation is the same document with no paths and no text.
    public class DiagramDocument
    {
        public int SchemaVersion { get; set; } = 1;

        // "Offence", "Defence" or "SpecialTeams"
        public string Unit { get; set; } = "Offence";

        // "American" or "Canadian": the game the diagram is drawn for, which sets the width of the field
        // and how many players a side may have. A diagram stored before there was a choice is American.
        public string Rules { get; set; } = "American";

        // How much of the field is shown
        public DiagramView View { get; set; } = new DiagramView();

        // Where the ball sits on the line of scrimmage
        public double BallX { get; set; }

        public List<DiagramPlayer> Players { get; set; } = new List<DiagramPlayer>();
        public List<DiagramDrawing> Drawings { get; set; } = new List<DiagramDrawing>();
    }
}
