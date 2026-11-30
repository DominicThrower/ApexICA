namespace Apex.Events.Data
{
    public class GuestBooking
    {
        public int GuestId { get; set; }
        public Guest Guest { get; set; } = null!;

        public int EventId { get; set; }
        public Event Event { get; set; } = null!;

        public bool Attended { get; set; } = false; // Track attendance
    }
}
