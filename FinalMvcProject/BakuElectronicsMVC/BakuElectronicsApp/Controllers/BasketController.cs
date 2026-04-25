using BakuElectronicsApp.Models;
using BakuElectronicsApp.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace BakuElectronicsApp.Controllers
{
    [Authorize]
    public class BasketController : Controller
    {
        private readonly IBasketService _basketService;
        private readonly UserManager<AppUser> _userManager;

        public BasketController(IBasketService basketService, UserManager<AppUser> userManager)
        {
            _basketService = basketService;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User)
                ?? throw new UnauthorizedAccessException();

            var data = await _basketService.GetBasketAsync(user.Id);
            return View(data);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(int productId)
        {
            var user = await _userManager.GetUserAsync(User)
                ?? throw new UnauthorizedAccessException();

            await _basketService.AddAsync(user.Id, productId);
            int count = await _basketService.GetCountAsync(user.Id);

            return Json(new { success = true, count });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Increase(int productId)
        {
            var user = await _userManager.GetUserAsync(User)
                ?? throw new UnauthorizedAccessException();

            try
            {
                await _basketService.IncreaseAsync(user.Id, productId);
                var basket = await _basketService.GetBasketAsync(user.Id);
                int count = await _basketService.GetCountAsync(user.Id);

                return Json(new
                {
                    success = true,
                    count,
                    totalAmount = basket.TotalAmount,
                    totalDiscount = basket.TotalDiscount
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Decrease(int productId)
        {
            var user = await _userManager.GetUserAsync(User)
                ?? throw new UnauthorizedAccessException();

            await _basketService.DecreaseAsync(user.Id, productId);
            var basket = await _basketService.GetBasketAsync(user.Id);
            int count = await _basketService.GetCountAsync(user.Id);

            return Json(new
            {
                success = true,
                count,
                totalAmount = basket.TotalAmount,
                totalDiscount = basket.TotalDiscount
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Remove(int productId)
        {
            var user = await _userManager.GetUserAsync(User)
                ?? throw new UnauthorizedAccessException();

            await _basketService.RemoveAsync(user.Id, productId);
            var basket = await _basketService.GetBasketAsync(user.Id);
            int count = await _basketService.GetCountAsync(user.Id);

            return Json(new
            {
                success = true,
                count,
                totalAmount = basket.TotalAmount,
                totalDiscount = basket.TotalDiscount,
                isEmpty = basket.IsEmpty
            });
        }
    }
}
