namespace TheWarRoomAPI.Diagrams
{
    // How much of the field a diagram shows, in yards behind and beyond the line of scrimmage
    public class DiagramView
    {
        public double YMin { get; set; } = -12;
        public double YMax { get; set; } = 18;
    }
}
