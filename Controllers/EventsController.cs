using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using P1_EventEase.Models;
using P1_EventEase.Services;

namespace P1_EventEase.Controllers
{
    // (Troelsen and Japikse, 2022)
    public class EventsController : Controller
    {
        private readonly EventEaseContext _context;
        private readonly IBlobStorageService _blobStorageService;

        public EventsController(EventEaseContext context, IBlobStorageService blobStorageService)
        {
            _context = context;
            _blobStorageService = blobStorageService;
        }

        // (Troelsen and Japikse, 2022)
        public async Task<IActionResult> Index()
        {
            var events = await _context.Events
                .Include(e => e.EventType)
                .ToListAsync();
            return View(events);
        }

        // (Troelsen and Japikse, 2022)
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var @event = await _context.Events
                .Include(e => e.EventType)
                .FirstOrDefaultAsync(m => m.EventID == id);

            if (@event == null) return NotFound();
            return View(@event);
        }

        // (Troelsen and Japikse, 2022)
        public IActionResult Create()
        {
            ViewData["EventTypeID"] = new SelectList(
                _context.EventTypes, "EventTypeID", "Name");
            return View();
        }

        // (Troelsen and Japikse, 2022)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("EventID,EventName,Description,EventStartDate,EventEndDate,EventTypeID")]
            Event @event, IFormFile? ImageFile)
        {
            if (ModelState.IsValid)
            {
                if (ImageFile != null && ImageFile.Length > 0)
                {
                    var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
                    var extension = Path.GetExtension(ImageFile.FileName).ToLower();
                    if (!allowedExtensions.Contains(extension))
                    {
                        ModelState.AddModelError("ImageFile", "Only image files are allowed.");
                        ViewData["EventTypeID"] = new SelectList(
                            _context.EventTypes, "EventTypeID", "Name", @event.EventTypeID);
                        return View(@event);
                    }
                    if (ImageFile.Length > 5 * 1024 * 1024)
                    {
                        ModelState.AddModelError("ImageFile", "Image must be less than 5MB.");
                        ViewData["EventTypeID"] = new SelectList(
                            _context.EventTypes, "EventTypeID", "Name", @event.EventTypeID);
                        return View(@event);
                    }
                    @event.ImageUrl = await _blobStorageService.UploadVenueImageAsync(
                        ImageFile, @event.EventName);
                }

                _context.Add(@event);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewData["EventTypeID"] = new SelectList(
                _context.EventTypes, "EventTypeID", "Name", @event.EventTypeID);
            return View(@event);
        }

        // (Troelsen and Japikse, 2022)
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var @event = await _context.Events.FindAsync(id);
            if (@event == null) return NotFound();

            ViewData["EventTypeID"] = new SelectList(
                _context.EventTypes, "EventTypeID", "Name", @event.EventTypeID);
            return View(@event);
        }

        // (Troelsen and Japikse, 2022)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id,
            [Bind("EventID,EventName,Description,EventStartDate,EventEndDate,EventTypeID,ImageUrl")]
            Event @event, IFormFile? ImageFile)
        {
            if (id != @event.EventID) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    if (ImageFile != null && ImageFile.Length > 0)
                    {
                        if (!string.IsNullOrEmpty(@event.ImageUrl))
                            await _blobStorageService.DeleteImageAsync(@event.ImageUrl);
                        @event.ImageUrl = await _blobStorageService.UploadVenueImageAsync(
                            ImageFile, @event.EventName);
                    }
                    _context.Update(@event);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EventExists(@event.EventID)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }

            ViewData["EventTypeID"] = new SelectList(
                _context.EventTypes, "EventTypeID", "Name", @event.EventTypeID);
            return View(@event);
        }

        // (Troelsen and Japikse, 2022)
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var @event = await _context.Events
                .Include(e => e.Bookings)
                .Include(e => e.EventType)
                .FirstOrDefaultAsync(m => m.EventID == id);

            if (@event == null) return NotFound();

            var activeBookings = @event.Bookings?
                .Where(b => b.Status != "Cancelled")
                .ToList() ?? new List<Booking>();

            ViewBag.HasActiveBookings = activeBookings.Any();
            ViewBag.ActiveBookingCount = activeBookings.Count;

            return View(@event);
        }

        // (Troelsen and Japikse, 2022)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var @event = await _context.Events
                .Include(e => e.Bookings)
                .FirstOrDefaultAsync(e => e.EventID == id);

            if (@event != null)
            {
                var activeBookings = @event.Bookings?
                    .Where(b => b.Status != "Cancelled")
                    .ToList() ?? new List<Booking>();

                if (activeBookings.Any())
                {
                    TempData["Error"] = $"Cannot delete '{@event.EventName}' — it has " +
                        $"{activeBookings.Count} active booking(s). " +
                        $"Please cancel or delete the bookings first.";
                    return RedirectToAction(nameof(Index));
                }

                if (!string.IsNullOrEmpty(@event.ImageUrl))
                    await _blobStorageService.DeleteImageAsync(@event.ImageUrl);

                _context.Events.Remove(@event);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        // (Troelsen and Japikse, 2022)
        private bool EventExists(int id)
        {
            return _context.Events.Any(e => e.EventID == id);
        }
    }
}
// Troelsen, A. and Japikse, P., 2022. Pro C# 10 with .NET 6: Foundational principles and practices in programming. 11th ed. New York: Apress.