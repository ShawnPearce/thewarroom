namespace TheWarRoomApp.Models
{
    // One position on the depth chart, with its players in rank order
    public class DepthChartPositionDto
    {
        public int PositionId { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;

        // In rank order: the first player is the starter
        public List<DepthChartPlayerDto> Players { get; set; } = new List<DepthChartPlayerDto>();
    }
}
