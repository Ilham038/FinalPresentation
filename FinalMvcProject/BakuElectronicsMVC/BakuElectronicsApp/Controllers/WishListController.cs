using BakuElectronicsApp.Models;
using BakuElectronicsApp.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace BakuElectronicsApp.Controllers
{
    [Authorize]
    public class WishlistController : Controller
    {
        private readonly IWishlistService _wishlistService;
        private readonly UserManager<AppUser> _userManager;

        public WishlistController(IWishlistService wishlistService, UserManager<AppUser> userManager)
        {
            _wishlistService = wishlistService;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User)
                ?? throw new UnauthorizedAccessException();

            var data = await _wishlistService.GetAllAsync(user.Id);
            return View(data);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Toggle(int productId)
        {
            var user = await _userManager.GetUserAsync(User)
                ?? throw new UnauthorizedAccessException();

            await _wishlistService.ToggleAsync(user.Id, productId);

            bool isInWishlist = await _wishlistService.IsInWishlistAsync(user.Id, productId);
            int count = await _wishlistService.GetCountAsync(user.Id);

            return Json(new
            {
                success = true,
                isInWishlist,
                count
            });
        }
    }
}
