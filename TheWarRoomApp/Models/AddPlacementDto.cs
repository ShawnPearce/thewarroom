using System.ComponentModel.DataAnnotations;

namespace TheWarRoomApp.Models
{
    // The player to add at a position on the depth chart
    public class AddPlacementDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "Choose a player.")]
        public int PlayerId { get; set; }
    }
}
