using TheWarRoomAPI.Models;

namespace TheWarRoomAPI.DTOs
{
    // One player listed at a position on the depth chart
    public class DepthChartPlayerDto
    {
        public int PlacementId { get; set; }
        public int PlayerId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public int? JerseyNumber { get; set; }
        public int Rank { get; set; }
        public RosterStatus Status { get; set; }
        public bool IsActive { get; set; }
    }
}
