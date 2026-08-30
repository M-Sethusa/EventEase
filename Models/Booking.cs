using System.ComponentModel.DataAnnotations;

namespace P1_EventEase.Models
{
    public class Booking
    {
        [Key]
        public int BookingID { get; set; }

        [Required(ErrorMessage = "Booking date is required.")]
        public DateTime BookingDate { get; set; }

        [Required(ErrorMessage = "Venue is required.")]
        public int VenueID { get; set; }

        [Required(ErrorMessage = "Event is required.")]
        public int EventID { get; set; }

        [RegularExpression("^(Pending|Confirmed|Cancelled)$",
            ErrorMessage = "Status must be Pending, Confirmed, or Cancelled.")]
        public string? Status { get; set; }

        public Venue? Venue { get; set; }
        public Event? Event { get; set; }
    }
}