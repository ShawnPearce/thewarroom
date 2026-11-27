namespace TheWarRoomApp.Models
{
    // One down of the grid, with a cell for each distance range from short to very long
    public class TendencyGridRowDto
    {
        public int Down { get; set; }
        public List<TendencySplitDto> Cells { get; set; } = new List<TendencySplitDto>();
    }
}
