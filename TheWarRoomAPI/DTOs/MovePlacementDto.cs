using TheWarRoomAPI.Models;

namespace TheWarRoomAPI.DTOs
{
    // Which way to move a player at a position on the depth chart: one step up or down
    public class MovePlacementDto
    {
        public MoveDirection Direction { get; set; }
    }
}
