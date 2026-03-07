using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CulturaSphere.Data;
using CulturaSphere.Models;

namespace CulturaSphere.Controllers
{
    [Authorize]
    public class PaymentsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PaymentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ======================================
        // GET: Payment Page
        // ======================================
        public async Task<IActionResult> Create(int bookingId)
        {
            var booking = await _context.Bookings
                .Include(b => b.Tickets)
                .ThenInclude(t => t.SeatType)
                .FirstOrDefaultAsync(b => b.BookingId == bookingId);

            if (booking == null)
                return NotFound();

            if (booking.Status == "Confirmed")
                return RedirectToAction("Receipt", new { bookingId });

            return View(booking);
        }

        // ======================================
        // POST: Process Payment
        // ======================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            int bookingId,
            string cardNumber,
            string expiryDate,
            string cvv)
        {
            var booking = await _context.Bookings
                .FirstOrDefaultAsync(b => b.BookingId == bookingId);

            if (booking == null)
                return NotFound();

            if (booking.Status == "Confirmed")
                return RedirectToAction("Receipt", new { bookingId });

            // Basic validation
            if (string.IsNullOrWhiteSpace(cardNumber) ||
                string.IsNullOrWhiteSpace(expiryDate) ||
                string.IsNullOrWhiteSpace(cvv))
            {
                ViewBag.Error = "All payment fields are required.";
                return View(booking);
            }

            if (cardNumber.Length < 12)
            {
                ViewBag.Error = "Invalid card number.";
                return View(booking);
            }

            if (cvv.Length < 3)
            {
                ViewBag.Error = "Invalid CVV.";
                return View(booking);
            }

            // Generate transaction ID
            var transactionId = Guid.NewGuid().ToString()
                .Replace("-", "")
                .Substring(0, 10)
                .ToUpper();

            var payment = new Payment
            {
                BookingId = bookingId,
                Amount = booking.TotalAmount,
                PaymentMethod = "Credit Card",
                TransactionId = transactionId,
                CardNumber = cardNumber.Substring(cardNumber.Length - 4), // store last 4 digits only
                CVV = null, // never store CVV
                PaymentDate = DateTime.Now
            };

            _context.Payments.Add(payment);

            // Update booking status
            booking.Status = "Confirmed";

            await _context.SaveChangesAsync();

            return RedirectToAction("Receipt", new { bookingId = bookingId });
        }

        // ======================================
        // Receipt Page
        // ======================================
        public async Task<IActionResult> Receipt(int bookingId)
        {
            var booking = await _context.Bookings
                .Include(b => b.Tickets)
                .ThenInclude(t => t.SeatType)
                .Include(b => b.Payment)
                .FirstOrDefaultAsync(b => b.BookingId == bookingId);

            if (booking == null)
                return NotFound();

            return View(booking);
        }
    }
}