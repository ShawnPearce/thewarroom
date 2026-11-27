namespace TheWarRoomAPI.DTOs
{
    // A game with its videos
    public class GameDetailDto : GameDto
    {
        public List<VideoDto> Videos { get; set; } = new List<VideoDto>();
    }
}
