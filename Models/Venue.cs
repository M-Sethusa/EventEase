using System.ComponentModel.DataAnnotations;

namespace P1_EventEase.Models
{
    public class Venue
    {
        [Key]
        public int VenueID { get; set; }

        [Required(ErrorMessage = "Venue name is required.")]
        [StringLength(100, ErrorMessage = "Venue name cannot exceed 100 characters.")]
        public string VenueName { get; set; } = null!;

        [Required(ErrorMessage = "Venue location is required.")]
        [StringLength(200, ErrorMessage = "Venue location cannot exceed 200 characters.")]
        public string VenueLocation { get; set; } = null!;

        [Required(ErrorMessage = "Capacity is required.")]
        [Range(1, 100000, ErrorMessage = "Capacity must be between 1 and 100,000.")]
        public int Capacity { get; set; }

        public string? ImageUrl { get; set; }

        public ICollection<Booking>? Bookings { get; set; }
    }
}