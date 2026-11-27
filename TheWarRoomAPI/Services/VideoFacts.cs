namespace TheWarRoomAPI.Services
{
    // What ffprobe found out about a file
    public class VideoFacts
    {
        // The container as ffprobe names it, for example "mov,mp4,m4a,3gp,3g2,mj2"
        public string Container { get; set; } = string.Empty;

        // Empty when the file has no picture
        public string? VideoCodec { get; set; }

        public int Width { get; set; }
        public int Height { get; set; }

        // The length of the picture in milliseconds
        public int DurationMs { get; set; }

        // How many pictures the video has, when the file says so
        public long? FrameCount { get; set; }
    }
}
