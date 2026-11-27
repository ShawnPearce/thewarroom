namespace TheWarRoomAPI.DTOs
{
    // How much of a report was counted
    public class StudyCreditDto
    {
        public int CreditedMs { get; set; }

        // Everything counted on this page so far
        public int PageTotalMs { get; set; }
    }
}
