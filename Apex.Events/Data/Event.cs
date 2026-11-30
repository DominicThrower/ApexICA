using System.ComponentModel.DataAnnotations;

namespace Apex.Events.Data
{
    public class Event
    {
        [Key]
        public int EventId { get; set; }
        [Required] public string Title { get; set; } = string.Empty;
        [Required] public DateTime Date { get; set; }
        
       

        public IList<GuestBooking> GuestBookings { get; set; } = new List<GuestBooking>();
        public IList<Staffing> Staffings { get; set; } = new List<Staffing>();
        
    }
}
