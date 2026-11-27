using TheWarRoomAPI.Models;

namespace TheWarRoomAPI.DTOs
{
    // How a play is tagged: run or pass, the down, the distance, and the team on offence
    public class PlayTagDto
    {
        public PlayType PlayType { get; set; }
        public int Down { get; set; }
        public int Distance { get; set; }
        public int OffenceTeamId { get; set; }
        public string OffenceTeamName { get; set; } = string.Empty;
    }
}
