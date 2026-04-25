using BakuElectronicsApp.Models;
using BakuElectronicsApp.Services.Interfaces;
using BakuElectronicsApp.ViewModels.Layout;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace BakuElectronicsApp.ViewComponents
{
    public class HeaderActionCountViewComponent : ViewComponent
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly IBasketService _basketService;
        private readonly IWishlistService _wishlistService;

        public HeaderActionCountViewComponent(
            UserManager<AppUser> userManager,
            IBasketService basketService,
            IWishlistService wishlistService)
        {
            _userManager = userManager;
            _basketService = basketService;
            _wishlistService = wishlistService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            HeaderActionCountVM vm = new();

            if (User.Identity?.IsAuthenticated == true)
            {
                var user = await _userManager.GetUserAsync((System.Security.Claims.ClaimsPrincipal)UserClaimsPrincipal);

                if (user is not null)
                {
                    vm.BasketCount = await _basketService.GetCountAsync(user.Id);
                    vm.WishlistCount = await _wishlistService.GetCountAsync(user.Id);
                }
            }

            return View(vm);
        }
    }
}
