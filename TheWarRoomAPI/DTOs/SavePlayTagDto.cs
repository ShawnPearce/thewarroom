using System.ComponentModel.DataAnnotations;
using TheWarRoomAPI.Models;

namespace TheWarRoomAPI.DTOs
{
    // The tag sent with a play: run or pass, the down, the distance, and the team on offence
    public class SavePlayTagDto
    {
        public PlayType PlayType { get; set; }

        [Range(1, 4, ErrorMessage = "The down must be between 1 and 4.")]
        public int Down { get; set; }

        [Range(1, 99, ErrorMessage = "The distance must be between 1 and 99 yards.")]
        public int Distance { get; set; }

        // The team on offence: one of the two teams in the game
        public int OffenceTeamId { get; set; }
    }
}
