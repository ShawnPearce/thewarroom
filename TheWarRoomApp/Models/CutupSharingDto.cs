namespace TheWarRoomApp.Models
{
    // Who a cutup is shared with: the whole team, position groups, and single players
    public class CutupSharingDto
    {
        public bool WholeTeam { get; set; }
        public List<GroupSummaryDto> Groups { get; set; } = new List<GroupSummaryDto>();
        public List<PersonDto> Players { get; set; } = new List<PersonDto>();
    }
}
