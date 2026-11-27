namespace TheWarRoomAPI.Services
{
    // ffmpeg or ffprobe could not do what was asked. The message is written for the person who uploaded the file.
    public class VideoToolException : Exception
    {
        public VideoToolException(string message) : base(message)
        {
        }
    }
}
