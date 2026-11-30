using System.ComponentModel.DataAnnotations;
using Apex.Catering.Data;
using Apex.Venues.Data;

namespace Apex.Events.Data
{
    public class Event
    {
        [Key]
        public int EventId { get; set; }
        [Required] public string Title { get; set; } = string.Empty;
        [Required] public DateTime Date { get; set; }
        
        public IList<EventType> EventType { get; set; } = new List<EventType>();
        public IList<GuestBooking> GuestBookings { get; set; } = new List<GuestBooking>();
        public IList<Staffing> Staffings { get; set; } = new List<Staffing>();
        public IList<FoodBooking> FoodBookings { get; set; } = new List<FoodBooking>();
    }
}
