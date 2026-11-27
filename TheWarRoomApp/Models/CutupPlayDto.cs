namespace TheWarRoomApp.Models
{
    // One play of a cutup, at its place in the order
    public class CutupPlayDto
    {
        public int Id { get; set; }
        public int Position { get; set; }
        public string? Title { get; set; }

        // The game the play comes from
        public DateOnly GameDate { get; set; }
        public string Matchup { get; set; } = string.Empty;

        // Where the play is in its source video
        public int StartMs { get; set; }
        public int EndMs { get; set; }

        // Where the play starts in the cutup: the length of all the plays before it.
        // Measured on the video once it has been made.
        public int OffsetMs { get; set; }
        public int DurationMs { get; set; }

        // What was drawn on the play, as JSON (the API's Diagrams/FilmDrawings.cs describes it). The drawings are part of the film,
        // so players get them too. Their times count from the start of the video the play was cut from (StartMs).
        public string? AnnotationsJson { get; set; }

        // For coaches only: the clip it was taken from and how that clip is tagged
        public int? ClipId { get; set; }
        public PlayTagDto? Tag { get; set; }
    }
}
