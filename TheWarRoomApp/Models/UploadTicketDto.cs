namespace TheWarRoomApp.Models
{
    // The answer to a started upload: the record that was made and where the browser sends the file
    public class UploadTicketDto
    {
        public int VideoId { get; set; }

        // A signed link the browser sends the file to with PUT.
        // Empty when film storage has no signed links: the file is then sent through the site.
        public string? UploadUrl { get; set; }

        // The Content-Type the browser must send with the file
        public string ContentType { get; set; } = string.Empty;
    }
}
