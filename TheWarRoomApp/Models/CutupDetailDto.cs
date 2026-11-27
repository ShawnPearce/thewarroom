namespace TheWarRoomApp.Models
{
    // A cutup with its plays in order
    public class CutupDetailDto : CutupDto
    {
        public List<CutupPlayDto> Plays { get; set; } = new List<CutupPlayDto>();

        // For coaches: who it is shared with. Empty for players.
        public CutupSharingDto? Sharing { get; set; }

        // For coaches, while the video has not been made: empty when it can be made, otherwise why it cannot
        public string? RenderProblem { get; set; }
    }
}
