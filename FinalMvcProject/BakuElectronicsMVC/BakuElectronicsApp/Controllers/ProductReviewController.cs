using BakuElectronicsApp.Models;
using BakuElectronicsApp.Services.Interfaces;
using BakuElectronicsApp.ViewModels.Products;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace BakuElectronicsApp.Controllers
{
    [Authorize]
    public class ProductReviewController : Controller
    {
        private readonly IProductReviewService _productReviewService;
        private readonly UserManager<AppUser> _userManager;

        public ProductReviewController(IProductReviewService productReviewService, UserManager<AppUser> userManager)
        {
            _productReviewService = productReviewService;
            _userManager = userManager;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProductReviewCreateVM vm, string slug)
        {
            var user = await _userManager.GetUserAsync(User)
                ?? throw new UnauthorizedAccessException();

            if (!ModelState.IsValid)
            {
                TempData["ReviewError"] = "Rəy göndərmək üçün bütün xanaları düzgün doldurun.";
                return RedirectToAction("Index", "ProductDetail", new { slug });
            }

            try
            {
                await _productReviewService.CreateAsync(user.Id, vm);
                TempData["ReviewSuccess"] = "Rəyiniz uğurla əlavə olundu.";
            }
            catch (Exception ex) when (ex is InvalidOperationException or KeyNotFoundException)
            {
                TempData["ReviewError"] = ex.Message;
            }

            return RedirectToAction("Index", "ProductDetail", new { slug });
        }
    }
}
