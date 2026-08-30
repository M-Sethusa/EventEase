using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using P1_EventEase.Models;

namespace P1_EventEase.Controllers
{
    // (Troelsen and Japikse, 2022)
    public class BookingsController : Controller
    {
        private readonly EventEaseContext _context;

        public BookingsController(EventEaseContext context)
        {
            _context = context;
        }

        // (Troelsen and Japikse, 2022)
        public async Task<IActionResult> Index(
            string searchString,
            int? eventTypeId,
            DateTime? startDate,
            DateTime? endDate,
            string availability)
        {
            ViewData["CurrentSearch"] = searchString;
            ViewData["EventTypeId"] = eventTypeId;
            ViewData["StartDate"] = startDate?.ToString("yyyy-MM-dd");
            ViewData["EndDate"] = endDate?.ToString("yyyy-MM-dd");
            ViewData["Availability"] = availability;

            ViewBag.EventTypes = new SelectList(
                await _context.EventTypes.ToListAsync(),
                "EventTypeID", "Name", eventTypeId);

            ViewBag.AvailabilityList = new SelectList(new[]
            {
                new { Value = "",          Text = "-- All --" },
                new { Value = "Available", Text = "Available (Not Confirmed)" },
                new { Value = "Booked",    Text = "Booked (Confirmed)" }
            }, "Value", "Text", availability ?? "");

            var bookings = _context.Bookings
                .Include(b => b.Event)
                    .ThenInclude(e => e.EventType)
                .Include(b => b.Venue)
                .AsQueryable();

            // Search by Booking ID or Event Name
            if (!string.IsNullOrEmpty(searchString))
            {
                if (int.TryParse(searchString, out int bookingId))
                    bookings = bookings.Where(b => b.BookingID == bookingId);
                else
                    bookings = bookings.Where(b =>
                        b.Event.EventName.ToLower().Contains(searchString.ToLower()));
            }

            // Filter by Event Type
            if (eventTypeId.HasValue)
                bookings = bookings.Where(b => b.Event.EventTypeID == eventTypeId.Value);

            // Filter by date range
            if (startDate.HasValue)
                bookings = bookings.Where(b => b.BookingDate.Date >= startDate.Value.Date);

            if (endDate.HasValue)
                bookings = bookings.Where(b => b.BookingDate.Date <= endDate.Value.Date);

            // Filter by availability
            if (!string.IsNullOrEmpty(availability))
            {
                if (availability == "Available")
                    bookings = bookings.Where(b => b.Status != "Confirmed");
                else if (availability == "Booked")
                    bookings = bookings.Where(b => b.Status == "Confirmed");
            }

            return View(await bookings.ToListAsync());
        }

        // (Troelsen and Japikse, 2022)
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var booking = await _context.Bookings
                .Include(b => b.Event)
                    .ThenInclude(e => e.EventType)
                .Include(b => b.Venue)
                .FirstOrDefaultAsync(m => m.BookingID == id);

            if (booking == null) return NotFound();
            return View(booking);
        }

        // (Troelsen and Japikse, 2022)
        public IActionResult Create()
        {
            ViewData["VenueID"] = new SelectList(_context.Venues, "VenueID", "VenueName");
            ViewData["EventID"] = new SelectList(_context.Events, "EventID", "EventName");
            ViewData["Status"] = new SelectList(new[] { "Pending", "Confirmed", "Cancelled" });
            return View();
        }

        // (Troelsen and Japikse, 2022)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("BookingID,BookingDate,VenueID,EventID,Status")] Booking booking)
        {
            if (ModelState.IsValid)
            {
                // Validate booking date is within the event's date range
                var selectedEvent = await _context.Events.FindAsync(booking.EventID);
                if (selectedEvent != null)
                {
                    if (booking.BookingDate.Date < selectedEvent.EventStartDate.Date ||
                        booking.BookingDate.Date > selectedEvent.EventEndDate.Date)
                    {
                        ModelState.AddModelError("BookingDate",
                            $"Booking date must fall between " +
                            $"{selectedEvent.EventStartDate:MMM dd, yyyy} and " +
                            $"{selectedEvent.EventEndDate:MMM dd, yyyy}.");
                    }
                }

                // Check for duplicate booking
                bool isDuplicate = await _context.Bookings
                    .AnyAsync(b => b.VenueID == booking.VenueID
                               && b.BookingDate.Date == booking.BookingDate.Date
                               && b.Status != "Cancelled");

                if (isDuplicate)
                {
                    ModelState.AddModelError("",
                        $"This venue is already booked on " +
                        $"{booking.BookingDate:MMMM dd, yyyy}. " +
                        $"Please choose a different date or venue.");
                }

                if (ModelState.IsValid)
                {
                    _context.Add(booking);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
            }

            ViewData["VenueID"] = new SelectList(
                _context.Venues, "VenueID", "VenueName", booking.VenueID);
            ViewData["EventID"] = new SelectList(
                _context.Events, "EventID", "EventName", booking.EventID);
            ViewData["Status"] = new SelectList(
                new[] { "Pending", "Confirmed", "Cancelled" }, booking.Status);
            return View(booking);
        }

        // (Troelsen and Japikse, 2022)
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var booking = await _context.Bookings.FindAsync(id);
            if (booking == null) return NotFound();

            ViewData["VenueID"] = new SelectList(
                _context.Venues, "VenueID", "VenueName", booking.VenueID);
            ViewData["EventID"] = new SelectList(
                _context.Events, "EventID", "EventName", booking.EventID);
            ViewData["Status"] = new SelectList(
                new[] { "Pending", "Confirmed", "Cancelled" }, booking.Status);
            return View(booking);
        }

        // (Troelsen and Japikse, 2022)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id,
            [Bind("BookingID,BookingDate,VenueID,EventID,Status")] Booking booking)
        {
            if (id != booking.BookingID) return NotFound();

            if (ModelState.IsValid)
            {
                // Validate booking date is within the event's date range
                var selectedEvent = await _context.Events.FindAsync(booking.EventID);
                if (selectedEvent != null)
                {
                    if (booking.BookingDate.Date < selectedEvent.EventStartDate.Date ||
                        booking.BookingDate.Date > selectedEvent.EventEndDate.Date)
                    {
                        ModelState.AddModelError("BookingDate",
                            $"Booking date must fall between " +
                            $"{selectedEvent.EventStartDate:MMM dd, yyyy} and " +
                            $"{selectedEvent.EventEndDate:MMM dd, yyyy}.");
                    }
                }

                // Check for duplicate booking excluding current
                bool isDuplicate = await _context.Bookings
                    .AnyAsync(b => b.VenueID == booking.VenueID
                               && b.BookingDate.Date == booking.BookingDate.Date
                               && b.BookingID != booking.BookingID
                               && b.Status != "Cancelled");

                if (isDuplicate)
                {
                    ModelState.AddModelError("",
                        $"This venue is already booked on " +
                        $"{booking.BookingDate:MMMM dd, yyyy}. " +
                        $"Please choose a different date or venue.");
                }

                if (ModelState.IsValid)
                {
                    try
                    {
                        _context.Update(booking);
                        await _context.SaveChangesAsync();
                    }
                    catch (DbUpdateConcurrencyException)
                    {
                        if (!BookingExists(booking.BookingID)) return NotFound();
                        else throw;
                    }
                    return RedirectToAction(nameof(Index));
                }
            }

            ViewData["VenueID"] = new SelectList(
                _context.Venues, "VenueID", "VenueName", booking.VenueID);
            ViewData["EventID"] = new SelectList(
                _context.Events, "EventID", "EventName", booking.EventID);
            ViewData["Status"] = new SelectList(
                new[] { "Pending", "Confirmed", "Cancelled" }, booking.Status);
            return View(booking);
        }

        // (Troelsen and Japikse, 2022)
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var booking = await _context.Bookings
                .Include(b => b.Event)
                    .ThenInclude(e => e.EventType)
                .Include(b => b.Venue)
                .FirstOrDefaultAsync(m => m.BookingID == id);

            if (booking == null) return NotFound();
            return View(booking);
        }

        // (Troelsen and Japikse, 2022)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var booking = await _context.Bookings.FindAsync(id);
            if (booking != null)
            {
                _context.Bookings.Remove(booking);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        // (Troelsen and Japikse, 2022)
        private bool BookingExists(int id)
        {
            return _context.Bookings.Any(e => e.BookingID == id);
        }
    }
}
// Troelsen, A. and Japikse, P., 2022. Pro C# 10 with .NET 6: Foundational principles and practices in programming. 11th ed. New York: Apress.