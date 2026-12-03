using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Apex.Catering.Data
{
    public class FoodBooking
    {
        [Key]
        public int FoodBookingId { get; set; }
        [Required]
        public int ClientReferenceId { get; set; }
        [Required]
        public int NumberOfGuests { get; set; }
        [Required]
        public int MenuId { get; set; }
        [JsonIgnore]
        public Menu Menu { get; set; } = null!;
    }
}
