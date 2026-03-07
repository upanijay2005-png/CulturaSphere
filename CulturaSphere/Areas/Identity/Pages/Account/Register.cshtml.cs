using CulturaSphere.Data;
using CulturaSphere.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CulturaSphere.Areas.Identity.Pages.Account
{
    public class RegisterModel : PageModel
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly ApplicationDbContext _context;

        public RegisterModel(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            ApplicationDbContext context)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _context = context;
        }

        [BindProperty]
        public InputModel Input { get; set; }

        public List<SelectListItem> Categories { get; set; }

        public class InputModel
        {
            public string Email { get; set; }
            public string Password { get; set; }
            public string ConfirmPassword { get; set; }
            public int? CategoryId { get; set; }
        }

        public void OnGet()
        {
            Categories = _context.Categories
                .Select(c => new SelectListItem
                {
                    Value = c.CategoryId.ToString(),
                    Text = c.Name
                }).ToList();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var user = new ApplicationUser
            {
                UserName = Input.Email,
                Email = Input.Email
            };

            var result = await _userManager.CreateAsync(user, Input.Password);

            if (result.Succeeded)
            {
                if (Input.CategoryId.HasValue)
                {
                    var preference = new UserPreference
                    {
                        UserId = user.Id,
                        CategoryId = Input.CategoryId.Value
                    };

                    _context.UserPreferences.Add(preference);
                    await _context.SaveChangesAsync();
                }

                await _signInManager.SignInAsync(user, false);

                return RedirectToPage("/Index");
            }

            return Page();
        }
    }
}