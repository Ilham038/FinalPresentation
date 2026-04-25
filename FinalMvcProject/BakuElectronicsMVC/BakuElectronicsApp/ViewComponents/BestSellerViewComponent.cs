using BakuElectronicsApp.Models;
using BakuElectronicsApp.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace BakuElectronicsApp.ViewComponents
{
    public class BestSellerViewComponent : ViewComponent
    {
        private readonly IProductService _productService;
        private readonly UserManager<AppUser> _userManager;

        public BestSellerViewComponent(IProductService productService, UserManager<AppUser> userManager)
        {
            _productService = productService;
            _userManager = userManager;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            string? userId = null;

            if (User.Identity?.IsAuthenticated == true)
            {
                var user = await _userManager.GetUserAsync((System.Security.Claims.ClaimsPrincipal)UserClaimsPrincipal);
                userId = user?.Id;
            }

            var data = await _productService.GetBestSellerProductsAsync(userId);
            return View(data);
        }
    }
}
