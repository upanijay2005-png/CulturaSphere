using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using CulturaSphere.Data;
using CulturaSphere.Models;

namespace CulturaSphere.Controllers
{
    public class EventsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EventsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ==========================================
        // LIST + SEARCH EVENTS
        // ==========================================
        public async Task<IActionResult> Index(
            string searchString,
            int? categoryId,
            int? venueId,
            DateTime? startDate,
            DateTime? endDate,
            decimal? minPrice,
            decimal? maxPrice)
        {
            var eventsQuery = _context.Events
                .Include(e => e.Category)
                .Include(e => e.Venue)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchString))
                eventsQuery = eventsQuery.Where(e =>
                    e.Title.Contains(searchString) ||
                    e.Description.Contains(searchString));

            if (categoryId.HasValue)
                eventsQuery = eventsQuery.Where(e => e.CategoryId == categoryId);

            if (venueId.HasValue)
                eventsQuery = eventsQuery.Where(e => e.VenueId == venueId);

            if (startDate.HasValue)
                eventsQuery = eventsQuery.Where(e => e.EventDate >= startDate);

            if (endDate.HasValue)
                eventsQuery = eventsQuery.Where(e => e.EventDate <= endDate);

            if (minPrice.HasValue)
                eventsQuery = eventsQuery.Where(e => e.BasePrice >= minPrice);

            if (maxPrice.HasValue)
                eventsQuery = eventsQuery.Where(e => e.BasePrice <= maxPrice);

            ViewBag.Categories = new SelectList(
                await _context.Categories.ToListAsync(),
                "CategoryId", "Name", categoryId);

            ViewBag.Venues = new SelectList(
                await _context.Venues.ToListAsync(),
                "VenueId", "Name", venueId);

            ViewBag.SearchString = searchString;
            ViewBag.StartDate = startDate?.ToString("yyyy-MM-dd");
            ViewBag.EndDate = endDate?.ToString("yyyy-MM-dd");
            ViewBag.MinPrice = minPrice;
            ViewBag.MaxPrice = maxPrice;

            return View(await eventsQuery
                .OrderBy(e => e.EventDate)
                .ToListAsync());
        }

        // ==========================================
        // EVENT DETAILS
        // ==========================================
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var eventItem = await _context.Events
                .Include(e => e.Category)
                .Include(e => e.Venue)
                .Include(e => e.Reviews)
                .Include(e => e.SeatTypes)
                .FirstOrDefaultAsync(e => e.EventId == id);

            if (eventItem == null)
                return NotFound();

            await EnsureSeatTypesExist(eventItem.EventId);

            eventItem = await _context.Events
                .Include(e => e.Category)
                .Include(e => e.Venue)
                .Include(e => e.Reviews)
                .Include(e => e.SeatTypes)
                .FirstOrDefaultAsync(e => e.EventId == id);

            return View(eventItem);
        }

        // ==========================================
        // ADMIN CREATE
        // ==========================================
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            ViewData["CategoryId"] = new SelectList(_context.Categories, "CategoryId", "Name");
            ViewData["VenueId"] = new SelectList(_context.Venues, "VenueId", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(Event eventItem)
        {
            if (!ModelState.IsValid)
            {
                ViewData["CategoryId"] = new SelectList(_context.Categories, "CategoryId", "Name", eventItem.CategoryId);
                ViewData["VenueId"] = new SelectList(_context.Venues, "VenueId", "Name", eventItem.VenueId);
                return View(eventItem);
            }

            _context.Events.Add(eventItem);
            await _context.SaveChangesAsync();

            await EnsureSeatTypesExist(eventItem.EventId);

            return RedirectToAction(nameof(Index));
        }

        // ==========================================
        // AUTO SEAT CREATION
        // ==========================================
        private async Task EnsureSeatTypesExist(int eventId)
        {
            var eventItem = await _context.Events.FindAsync(eventId);
            if (eventItem == null) return;

            var hasSeats = await _context.SeatTypes
                .AnyAsync(s => s.EventId == eventId);

            if (!hasSeats)
            {
                var vip = new SeatType
                {
                    TypeName = "VIP",
                    Price = eventItem.BasePrice + 2000,
                    TotalSeats = 50,
                    AvailableSeats = 50,
                    EventId = eventId
                };

                var standard = new SeatType
                {
                    TypeName = "Standard",
                    Price = eventItem.BasePrice,
                    TotalSeats = 150,
                    AvailableSeats = 150,
                    EventId = eventId
                };

                var economy = new SeatType
                {
                    TypeName = "Economy",
                    Price = eventItem.BasePrice - 500,
                    TotalSeats = 200,
                    AvailableSeats = 200,
                    EventId = eventId
                };

                _context.SeatTypes.AddRange(vip, standard, economy);
                await _context.SaveChangesAsync();
            }
        }
    }
}