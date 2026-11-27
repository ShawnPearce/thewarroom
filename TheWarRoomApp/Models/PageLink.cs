namespace TheWarRoomApp.Models
{
    // One step in the trail of links at the top of a page. The last step, the page itself, has no address.
    public class PageLink
    {
        public PageLink(string text, string? url)
        {
            Text = text;
            Url = url;
        }

        public string Text { get; set; }
        public string? Url { get; set; }
    }
}
