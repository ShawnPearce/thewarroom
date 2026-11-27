using System.ComponentModel.DataAnnotations;

namespace TheWarRoomApp.Models
{
    // An edited film, as a row in the list
    public class CutupDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }

        // The Monday of the week this film is meant for, when the coach said so
        [Display(Name = "For the week of")]
        public DateOnly? ForWeekOf { get; set; }

        public CutupStatus Status { get; set; }

        // True when the cutup has been made into a video that can be played
        public bool HasVideo { get; set; }

        // How far the making of the video has come, from 0 to 100
        public int ProgressPercent { get; set; }

        // For coaches: why the video could not be made, when Status is Failed
        public string? FailureReason { get; set; }

        public int PlayCount { get; set; }

        // The length of all its plays one after another, in milliseconds.
        // Measured on the video once it has been made; added up from the plays before that.
        public int DurationMs { get; set; }

        public string CreatedBy { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }

        // For coaches: who it is shared with, in words ("Whole team", "Receivers", "#7 Jalen Carter")
        public List<string> SharedWith { get; set; } = new List<string>();

        // True when the current user may change, share and delete it (coaches)
        public bool CanManage { get; set; }
    }
}
