using TheWarRoomAPI.Models;

namespace TheWarRoomAPI.Services
{
    // One of the current user's position groups, with the unit it belongs to
    public class CurrentUserGroup
    {
        public int Id { get; set; }
        public TeamUnit Unit { get; set; }
    }
}
