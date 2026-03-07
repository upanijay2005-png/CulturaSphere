using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CulturaSphere.Data;
using CulturaSphere.Models;

namespace CulturaSphere.Controllers
{
    [Authorize]
    public class BookingsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public BookingsController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // =====================================
        // GET: Book Ticket
        // =====================================
        public async Task<IActionResult> Create(int eventId)
        {
            var eventItem = await _context.Events
                .Include(e => e.SeatTypes)
                .FirstOrDefaultAsync(e => e.EventId == eventId);

            if (eventItem == null)
                return NotFound();

            return View(eventItem);
        }

        // =====================================
        // POST: Create Booking (SAFE VERSION)
        // =====================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int eventId, int seatTypeId, int quantity)
        {
            if (quantity <= 0)
            {
                TempData["Error"] = "Quantity must be greater than 0.";
                return RedirectToAction("Create", new { eventId });
            }

            var seatType = await _context.SeatTypes
                .Include(s => s.Event)
                .FirstOrDefaultAsync(s => s.SeatTypeId == seatTypeId && s.EventId == eventId);

            if (seatType == null)
                return NotFound();

            // 🚨 Prevent Overbooking
            if (seatType.AvailableSeats < quantity)
            {
                TempData["Error"] = "Not enough seats available.";
                return RedirectToAction("Create", new { eventId });
            }

            var user = await _userManager.GetUserAsync(User);

            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                // Create Booking
                var booking = new Booking
                {
                    EventId = eventId,
                    UserId = user.Id,
                    BookingDate = DateTime.Now,
                    Status = "Pending",
                    TotalAmount = seatType.Price * quantity
                };

                _context.Bookings.Add(booking);
                await _context.SaveChangesAsync();

                // Create Ticket
                var ticket = new Ticket
                {
                    BookingId = booking.BookingId,
                    SeatTypeId = seatTypeId,
                    Quantity = quantity
                };

                _context.Tickets.Add(ticket);

                // Deduct Seats
                seatType.AvailableSeats -= quantity;

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return RedirectToAction("Create", "Payments", new { bookingId = booking.BookingId });
            }
            catch
            {
                await transaction.RollbackAsync();
                TempData["Error"] = "Booking failed. Please try again.";
                return RedirectToAction("Create", new { eventId });
            }
        }

        // =====================================
        // MY BOOKING HISTORY
        // =====================================
        public async Task<IActionResult> MyBookings()
        {
            var user = await _userManager.GetUserAsync(User);

            var bookings = await _context.Bookings
                .Where(b => b.UserId == user.Id)
                .Include(b => b.Event)
                .Include(b => b.Tickets)
                    .ThenInclude(t => t.SeatType)
                .OrderByDescending(b => b.BookingDate)
                .ToListAsync();

            return View(bookings);
        }
    }
}