namespace Apex.Events.Data
{
    public class Guest
    {
        public int GuestId { get; set; }
        public required string Name { get; set; }
        public IList<GuestBooking> Guestbookings { get; set; } = new List<GuestBooking>();
    }
}
