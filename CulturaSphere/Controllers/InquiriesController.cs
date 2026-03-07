using System;
using System.Linq;
using System.Threading.Tasks;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CulturaSphere.Data;
using CulturaSphere.Models;

namespace CulturaSphere.Controllers
{
    public class InquiriesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public InquiriesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ===============================
        // ADMIN DASHBOARD
        // ===============================
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Index(string searchString, string statusFilter)
        {
            var inquiries = _context.Inquiries
                .Include(i => i.Event)
                .Include(i => i.User)
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                inquiries = inquiries.Where(i =>
                    i.Name.Contains(searchString) ||
                    i.Email.Contains(searchString) ||
                    i.Subject.Contains(searchString));
            }

            if (!string.IsNullOrEmpty(statusFilter))
            {
                inquiries = inquiries.Where(i => i.Status == statusFilter);
            }

            var list = await inquiries
                .OrderByDescending(i => i.CreatedAt)
                .ToListAsync();

            ViewBag.TotalCount = await _context.Inquiries.CountAsync();
            ViewBag.PendingCount = await _context.Inquiries.CountAsync(i => i.Status == "Pending");
            ViewBag.RespondedCount = await _context.Inquiries.CountAsync(i => i.Status == "Responded");

            return View(list);
        }

        // ===============================
        // MEMBER VIEW
        // ===============================
        [Authorize]
        public async Task<IActionResult> MyInquiries()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var inquiries = await _context.Inquiries
                .Where(i => i.UserId == userId)
                .Include(i => i.Event)
                .OrderByDescending(i => i.CreatedAt)
                .ToListAsync();

            return View(inquiries);
        }

        // ===============================
        // VIEW DETAILS
        // ===============================
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var inquiry = await _context.Inquiries
                .Include(i => i.Event)
                .Include(i => i.User)
                .FirstOrDefaultAsync(m => m.InquiryId == id);

            if (inquiry == null) return NotFound();

            return View(inquiry);
        }

        // ===============================
        // CREATE INQUIRY (PUBLIC)
        // ===============================
        [AllowAnonymous]
        public IActionResult Create()
        {
            ViewData["EventId"] = new SelectList(_context.Events, "EventId", "Title");
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Inquiry inquiry)
        {
            if (ModelState.IsValid)
            {
                inquiry.Status = "Pending";
                inquiry.CreatedAt = DateTime.Now;

                if (User.Identity.IsAuthenticated)
                {
                    inquiry.UserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                }

                _context.Inquiries.Add(inquiry);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(ThankYou));
            }

            ViewData["EventId"] = new SelectList(_context.Events, "EventId", "Title", inquiry.EventId);
            return View(inquiry);
        }

        // ===============================
        // THANK YOU PAGE
        // ===============================
        [AllowAnonymous]
        public IActionResult ThankYou()
        {
            return View();
        }

        // ===============================
        // ADMIN RESPONSE
        // ===============================
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var inquiry = await _context.Inquiries
                .FirstOrDefaultAsync(i => i.InquiryId == id);

            if (inquiry == null) return NotFound();

            return View(inquiry);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, Inquiry inquiry)
        {
            var existingInquiry = await _context.Inquiries.FindAsync(id);

            if (existingInquiry == null) return NotFound();

            existingInquiry.AdminResponse = inquiry.AdminResponse;
            existingInquiry.Status = inquiry.Status;

            if (inquiry.Status == "Responded")
            {
                existingInquiry.RespondedAt = DateTime.Now;
            }

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // ===============================
        // DELETE
        // ===============================
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            var inquiry = await _context.Inquiries
                .FirstOrDefaultAsync(m => m.InquiryId == id);

            return View(inquiry);
        }

        [HttpPost, ActionName("Delete")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var inquiry = await _context.Inquiries.FindAsync(id);

            if (inquiry != null)
            {
                _context.Inquiries.Remove(inquiry);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}