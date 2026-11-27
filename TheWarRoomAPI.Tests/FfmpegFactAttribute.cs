namespace TheWarRoomAPI.Tests
{
    // A test that runs the real ffmpeg programs. It is skipped on a computer where they are not installed.
    public sealed class FfmpegFactAttribute : FactAttribute
    {
        public FfmpegFactAttribute()
        {
            if (FfmpegVideoToolsTests.NewTools().Problem != null)
            {
                Skip = "ffmpeg is not installed on this computer.";
            }
        }
    }
}
