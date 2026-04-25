using BakuElectronicsApp.Data;
using BakuElectronicsApp.Helpers.Constants;
using BakuElectronicsApp.Models;
using BakuElectronicsApp.ViewModels.Dashboard;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BakuElectronicsApp.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = $"{Role.SuperAdmin},{Role.Admin}")]
    public class DashboardController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly AppDbContext _context;

        public DashboardController(UserManager<AppUser> userManager, AppDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var currentUser = await _userManager.GetUserAsync(User);

            if (currentUser is null)
                return RedirectToAction("Login", "Account", new { area = "" });

            var roles = await _userManager.GetRolesAsync(currentUser);

            DashboardVM model = new()
            {
                FullName = currentUser.FullName,
                Role = roles.FirstOrDefault() ?? Role.Admin,
                UserCount = await _userManager.Users.CountAsync(),
                ProductCount = await _context.Products.CountAsync(),
                CategoryCount = await _context.Categories.CountAsync(),
                OrderCount = await _context.Orders.CountAsync()
            };

            return View(model);
        }
    }
}
