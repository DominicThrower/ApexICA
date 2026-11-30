namespace Apex.Events.Data
{
    public class GuestBooking
    {
        public Guest Guest { get; set; } = null!;
        public Event Event { get; set; } = null!;
        public bool Attended { get; set; } = false; // Track attendance
    }
}
