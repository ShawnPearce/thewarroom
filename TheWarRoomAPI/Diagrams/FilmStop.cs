namespace TheWarRoomAPI.Diagrams
{
    // One moment the video stops at, with the arrows and text shown while it is stopped
    public class FilmStop
    {
        // Where the video stops: milliseconds from the start of the video the play is cut from
        public int AtMs { get; set; }

        // How long it stays stopped, in milliseconds
        public int HoldMs { get; set; }

        public List<FilmMark> Marks { get; set; } = new List<FilmMark>();
    }
}
