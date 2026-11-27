using TheWarRoomAPI.DTOs;

namespace TheWarRoomAPI.Services
{
    // The team itself: registering a new team with its head coach, and reading and changing its settings
    public interface ITeamService
    {
        // Creates the team and its head coach, then signs the head coach in
        Task<LoginResultDto> RegisterAsync(RegisterTeamDto dto);

        Task<TeamDto?> GetAsync(CurrentUser currentUser);

        Task<bool> UpdateAsync(CurrentUser currentUser, UpdateTeamDto dto);
    }
}
