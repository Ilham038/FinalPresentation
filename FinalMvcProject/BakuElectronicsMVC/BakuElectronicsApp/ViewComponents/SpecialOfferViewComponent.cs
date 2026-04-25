using BakuElectronicsApp.Models;
using BakuElectronicsApp.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace BakuElectronicsApp.ViewComponents
{
    public class SpecialOfferViewComponent : ViewComponent
    {
        private readonly IProductService _productService;
        private readonly UserManager<AppUser> _userManager;
        private readonly ICategoryService _categoryService;

        public SpecialOfferViewComponent(
            IProductService productService,
            UserManager<AppUser> userManager,
            ICategoryService categoryService)
        {
            _productService = productService;
            _userManager = userManager;
            _categoryService = categoryService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            string? userId = null;

            if (User.Identity?.IsAuthenticated == true)
            {
                var user = await _userManager.GetUserAsync((System.Security.Claims.ClaimsPrincipal)UserClaimsPrincipal);
                userId = user?.Id;
            }

            var data = await _productService.GetSpecialOfferProductsAsync(null, userId);
            ViewBag.SpecialOfferCategories = await _categoryService.GetAllForMenuAsync();

            return View(data);
        }
    }
}
