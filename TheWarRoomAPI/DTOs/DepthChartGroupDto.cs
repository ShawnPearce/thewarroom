using TheWarRoomAPI.Models;

namespace TheWarRoomAPI.DTOs
{
    // One position group on the depth chart, with its positions
    public class DepthChartGroupDto
    {
        public int GroupId { get; set; }
        public string GroupName { get; set; } = string.Empty;
        public TeamUnit Unit { get; set; }

        // True when the current user may change the order at this group's positions
        public bool CanEdit { get; set; }

        public List<DepthChartPositionDto> Positions { get; set; } = new List<DepthChartPositionDto>();
    }
}
