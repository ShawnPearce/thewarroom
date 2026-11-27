namespace TheWarRoomApp.Models
{
    // A video with the game it belongs to and its clips in the order they happen
    public class VideoDetailDto : VideoDto
    {
        public DateOnly GameDate { get; set; }
        public string? GameLabel { get; set; }

        // The two teams of the game: one of them is on offence in every tagged play
        public int HomeTeamId { get; set; }
        public string HomeTeamName { get; set; } = string.Empty;
        public int AwayTeamId { get; set; }
        public string AwayTeamName { get; set; } = string.Empty;

        // How many downs a play can be tagged with: four in American football, three in Canadian football
        public int Downs { get; set; } = 4;

        public List<ClipDto> Clips { get; set; } = new List<ClipDto>();
    }
}
