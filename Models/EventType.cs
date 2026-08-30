using System.ComponentModel.DataAnnotations;

namespace P1_EventEase.Models
{
    // (Troelsen and Japikse, 2022)
    public class EventType
    {
        [Key]
        public int EventTypeID { get; set; }

        [Required(ErrorMessage = "Event type name is required.")]
        [StringLength(100, ErrorMessage = "Event type name cannot exceed 100 characters.")]
        public string Name { get; set; } = null!;

        public ICollection<Event>? Events { get; set; }
    }
}
// Troelsen, A. and Japikse, P., 2022. Pro C# 10 with .NET 6: Foundational principles and practices in programming. 11th ed. New York: Apress.