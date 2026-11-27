namespace TheWarRoomAPI.Diagrams
{
    // What a coach drew on a play. It is stored as JSON text with the clip.
    //
    // A drawing belongs to one moment of the play. When the play is shown, the video stops at that moment
    // for a few seconds with the arrows and text over the picture, and then carries on.
    public class FilmDrawings
    {
        public int SchemaVersion { get; set; } = 1;

        // The moments the video stops at, in the order they come
        public List<FilmStop> Stops { get; set; } = new List<FilmStop>();
    }
}
