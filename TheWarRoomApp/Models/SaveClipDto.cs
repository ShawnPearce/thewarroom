using System.ComponentModel.DataAnnotations;

namespace TheWarRoomApp.Models
{
    // What a coach sends to mark a play in a video, or to change one
    public class SaveClipDto
    {
        // Used when the clip is created; a clip stays in its video afterwards
        public int VideoId { get; set; }

        // Milliseconds from the start of the video
        [Range(0, int.MaxValue, ErrorMessage = "The start cannot be before the beginning of the video.")]
        public int StartMs { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "The end cannot be before the beginning of the video.")]
        public int EndMs { get; set; }

        [StringLength(100, ErrorMessage = "The note can't exceed 100 characters.")]
        public string? Title { get; set; }

        // Leave empty for a play that is not tagged
        public SavePlayTagDto? Tag { get; set; }
    }
}
