namespace TheWarRoomAPI.Services
{
    // How a video file reaches the browser: a signed link to go to, or the file on this computer to send
    public class FilmFile
    {
        public string? SignedLink { get; set; }
        public string? Path { get; set; }
        public string ContentType { get; set; } = "video/mp4";
    }
}
