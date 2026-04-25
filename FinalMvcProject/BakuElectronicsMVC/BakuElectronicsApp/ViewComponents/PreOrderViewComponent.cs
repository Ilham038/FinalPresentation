using BakuElectronicsApp.Models;
using BakuElectronicsApp.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace BakuElectronicsApp.ViewComponents
{
    public class PreOrderViewComponent : ViewComponent
    {
        private readonly IProductService _productService;
        private readonly UserManager<AppUser> _userManager;

        public PreOrderViewComponent(IProductService productService, UserManager<AppUser> userManager)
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

            var data = await _productService.GetPreOrderProductsAsync(userId);
            return View(data);
        }
    }
}
