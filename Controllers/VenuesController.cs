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
    public class VenuesController : Controller
    {
        private readonly EventEaseContext _context;
        private readonly IBlobStorageService _blobStorageService;

        // (Troelsen and Japikse, 2022)
        public VenuesController(EventEaseContext context, IBlobStorageService blobStorageService)
        {
            _context = context;
            _blobStorageService = blobStorageService;
        }

        // (Troelsen and Japikse, 2022)
        public async Task<IActionResult> Index()
        {
            return View(await _context.Venues.ToListAsync());
        }

        // (Troelsen and Japikse, 2022)
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var venue = await _context.Venues.FirstOrDefaultAsync(m => m.VenueID == id);
            if (venue == null) return NotFound();
            return View(venue);
        }

        // (Troelsen and Japikse, 2022)
        public IActionResult Create()
        {
            return View();
        }

        // (Troelsen and Japikse, 2022)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("VenueID,VenueName,VenueLocation,Capacity")] Venue venue, IFormFile? ImageFile)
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
                        return View(venue);
                    }
                    if (ImageFile.Length > 5 * 1024 * 1024)
                    {
                        ModelState.AddModelError("ImageFile", "Image must be less than 5MB.");
                        return View(venue);
                    }
                    venue.ImageUrl = await _blobStorageService.UploadVenueImageAsync(ImageFile, venue.VenueName);
                }

                _context.Add(venue);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(venue);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var venue = await _context.Venues.FindAsync(id);
            if (venue == null) return NotFound();
            return View(venue);
        }

        // (Troelsen and Japikse, 2022)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("VenueID,VenueName,VenueLocation,Capacity,ImageUrl")] Venue venue, IFormFile? ImageFile)
        {
            if (id != venue.VenueID) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    if (ImageFile != null && ImageFile.Length > 0)
                    {
                        if (!string.IsNullOrEmpty(venue.ImageUrl))
                            await _blobStorageService.DeleteImageAsync(venue.ImageUrl);
                        venue.ImageUrl = await _blobStorageService.UploadVenueImageAsync(ImageFile, venue.VenueName);
                    }
                    _context.Update(venue);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!VenueExists(venue.VenueID)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(venue);
        }

        // (Troelsen and Japikse, 2022)
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var venue = await _context.Venues
                .Include(v => v.Bookings)
                .FirstOrDefaultAsync(m => m.VenueID == id);

            if (venue == null) return NotFound();

            var activeBookings = venue.Bookings?
                .Where(b => b.Status != "Cancelled")
                .ToList() ?? new List<Booking>();

            ViewBag.HasActiveBookings = activeBookings.Any();
            ViewBag.ActiveBookingCount = activeBookings.Count;

            return View(venue);
        }

        // (Troelsen and Japikse, 2022)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var venue = await _context.Venues
                .Include(v => v.Bookings)
                .FirstOrDefaultAsync(v => v.VenueID == id);

            if (venue != null)
            {
                var activeBookings = venue.Bookings?
                    .Where(b => b.Status != "Cancelled")
                    .ToList() ?? new List<Booking>();

                if (activeBookings.Any())
                {
                    TempData["Error"] = $"Cannot delete '{venue.VenueName}' — it has {activeBookings.Count} active booking(s). Please cancel or delete the bookings first.";
                    return RedirectToAction(nameof(Index));
                }

                if (!string.IsNullOrEmpty(venue.ImageUrl))
                    await _blobStorageService.DeleteImageAsync(venue.ImageUrl);

                _context.Venues.Remove(venue);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool VenueExists(int id)
        {
            return _context.Venues.Any(e => e.VenueID == id);
        }
    }
}

// Troelsen, A. and Japikse, P., 2022. Pro C# 10 with .NET 6: Foundational principles and practices in programming. 11th ed. New York: Apress.