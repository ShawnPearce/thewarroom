using TheWarRoomAPI.Models;

namespace TheWarRoomAPI.DTOs
{
    // The runs and passes in one group of tagged plays, and the tendency worked out from them
    public class TendencySplitDto
    {
        // What the group is: one down, one distance range, both (a cell of the grid), or neither
        public int? Down { get; set; }
        public DistanceRange? Distance { get; set; }

        public int Runs { get; set; }
        public int Passes { get; set; }

        // The sample size: runs + passes
        public int Plays { get; set; }

        // Percentages to one decimal. Both are empty when there are no plays, which is shown as "No data".
        public decimal? RunPercent { get; set; }
        public decimal? PassPercent { get; set; }
    }
}
