namespace TheWarRoomApp.Models;

// The error page: the id of the request that failed, when there is one
public class ErrorViewModel
{
    public string? RequestId { get; set; }

    public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
}