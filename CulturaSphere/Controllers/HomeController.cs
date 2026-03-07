using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CulturaSphere.Data;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace CulturaSphere.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var today = DateTime.Today;

            var upcomingEvents = await _context.Events
                .Where(e => e.EventDate.Date >= today)
                .OrderBy(e => e.EventDate)
                .Take(5)
                .ToListAsync();

            return View(upcomingEvents);
        }

        public IActionResult Privacy()
        {
            return View();
        }
    }
}