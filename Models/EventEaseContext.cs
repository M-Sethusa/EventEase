using Microsoft.EntityFrameworkCore;

namespace P1_EventEase.Models
{
    // (Troelsen and Japikse, 2022)
    public class EventEaseContext : DbContext
    {
        public EventEaseContext(DbContextOptions<EventEaseContext> options)
            : base(options)
        {
        }

        public DbSet<Venue> Venues { get; set; }
        public DbSet<Event> Events { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<EventType> EventTypes { get; set; }

        // (Troelsen and Japikse, 2022)
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Booking -> Venue relationship
            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Venue)
                .WithMany(v => v.Bookings)
                .HasForeignKey(b => b.VenueID)
                .OnDelete(DeleteBehavior.Restrict);

            // Booking -> Event relationship
            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Event)
                .WithMany(e => e.Bookings)
                .HasForeignKey(b => b.EventID)
                .OnDelete(DeleteBehavior.Restrict);

            // Event -> EventType relationship
            modelBuilder.Entity<Event>()
                .HasOne(e => e.EventType)
                .WithMany(et => et.Events)
                .HasForeignKey(e => e.EventTypeID)
                .OnDelete(DeleteBehavior.Restrict);

            // Seed EventType lookup data
            modelBuilder.Entity<EventType>().HasData(
                new EventType { EventTypeID = 1, Name = "Conference" },
                new EventType { EventTypeID = 2, Name = "Wedding" },
                new EventType { EventTypeID = 3, Name = "Concert" },
                new EventType { EventTypeID = 4, Name = "Corporate Event" },
                new EventType { EventTypeID = 5, Name = "Birthday Party" },
                new EventType { EventTypeID = 6, Name = "Exhibition" },
                new EventType { EventTypeID = 7, Name = "Workshop" },
                new EventType { EventTypeID = 8, Name = "Seminar" },
                new EventType { EventTypeID = 9, Name = "Gala Dinner" },
                new EventType { EventTypeID = 10, Name = "Sports Event" }
            );
        }
    }
}
// Troelsen, A. and Japikse, P., 2022. Pro C# 10 with .NET 6: Foundational principles and practices in programming. 11th ed. New York: Apress.