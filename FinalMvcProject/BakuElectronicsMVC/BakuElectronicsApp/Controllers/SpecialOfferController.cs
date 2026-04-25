using BakuElectronicsApp.Models;
using BakuElectronicsApp.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace BakuElectronicsApp.Controllers
{
    public class SpecialOfferController : Controller
    {
        private readonly IProductService _productService;
        private readonly UserManager<AppUser> _userManager;

        public SpecialOfferController(IProductService productService, UserManager<AppUser> userManager)
        {
            _productService = productService;
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> Filter(int? categoryId)
        {
            string? userId = null;

            if (User.Identity?.IsAuthenticated == true)
            {
                var user = await _userManager.GetUserAsync(User);
                userId = user?.Id;
            }

            var data = await _productService.GetSpecialOfferProductsAsync(categoryId, userId);
            return PartialView("_SpecialOfferProductsPartial", data);
        }
    }
}
