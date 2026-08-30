using System.ComponentModel.DataAnnotations;

namespace P1_EventEase.Models
{
    // (Troelsen and Japikse, 2022)
    public class Event : IValidatableObject
    {
        [Key]
        public int EventID { get; set; }

        [Required(ErrorMessage = "Event name is required.")]
        [StringLength(100, ErrorMessage = "Event name cannot exceed 100 characters.")]
        public string EventName { get; set; } = null!;

        [Required(ErrorMessage = "Description is required.")]
        [StringLength(1000, ErrorMessage = "Description cannot exceed 1,000 characters.")]
        public string Description { get; set; } = null!;

        [Required(ErrorMessage = "Event start date is required.")]
        public DateTime EventStartDate { get; set; }

        [Required(ErrorMessage = "Event end date is required.")]
        public DateTime EventEndDate { get; set; }

        [Required(ErrorMessage = "Event type is required.")]
        public int EventTypeID { get; set; }

        public EventType? EventType { get; set; }

        public string? ImageUrl { get; set; }

        public ICollection<Booking>? Bookings { get; set; }

        // (Troelsen and Japikse, 2022)
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (EventEndDate <= EventStartDate)
            {
                yield return new ValidationResult(
                    "End date must be after the start date.",
                    new[] { nameof(EventEndDate) });
            }
        }
    }
}
// Troelsen, A. and Japikse, P., 2022. Pro C# 10 with .NET 6: Foundational principles and practices in programming. 11th ed. New York: Apress.