namespace TheWarRoomApp.Models
{
    // A playbook with its formations
    public class PlaybookDetailDto : PlaybookDto
    {
        public List<FormationSummaryDto> Formations { get; set; } = new List<FormationSummaryDto>();
    }
}
