using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CulturaSphere.Data;
using CulturaSphere.Models;

namespace CulturaSphere.Controllers
{
    [Authorize]
    public class UserPreferencesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public UserPreferencesController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // VIEW USER PREFERENCES
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);

            var preferences = await _context.UserPreferences
                .Include(p => p.Category)
                .Where(p => p.UserId == user.Id)
                .ToListAsync();

            return View(preferences);
        }

        // SHOW CREATE FORM
        public IActionResult Create()
        {
            ViewBag.Categories = new SelectList(
                _context.Categories,
                "CategoryId",
                "Name");

            return View();
        }

        // SAVE PREFERENCE
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int categoryId)
        {
            var user = await _userManager.GetUserAsync(User);

            bool exists = await _context.UserPreferences
                .AnyAsync(p => p.UserId == user.Id && p.CategoryId == categoryId);

            if (!exists)
            {
                var preference = new UserPreference
                {
                    UserId = user.Id,
                    CategoryId = categoryId
                };

                _context.UserPreferences.Add(preference);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        // DELETE PREFERENCE
        public async Task<IActionResult> Delete(int id)
        {
            var preference = await _context.UserPreferences.FindAsync(id);

            if (preference != null)
            {
                _context.UserPreferences.Remove(preference);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}