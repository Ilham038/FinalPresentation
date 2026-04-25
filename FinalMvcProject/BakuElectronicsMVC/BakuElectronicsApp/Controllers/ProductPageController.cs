using BakuElectronicsApp.Models;
using BakuElectronicsApp.Services.Interfaces;
using BakuElectronicsApp.ViewModels.Products;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace BakuElectronicsApp.Controllers
{
    public class ProductPageController : Controller
    {
        private readonly IProductService _productService;
        private readonly UserManager<AppUser> _userManager;
        private readonly ICategoryService _categoryService;

        public ProductPageController(
            IProductService productService,
            UserManager<AppUser> userManager,
            ICategoryService categoryService)
        {
            _productService = productService;
            _userManager = userManager;
            _categoryService = categoryService;
        }

        public async Task<IActionResult> Index(ProductFilterVM filter)
        {
            string? userId = null;

            if (User.Identity?.IsAuthenticated == true)
            {
                var user = await _userManager.GetUserAsync(User);
                userId = user?.Id;
            }

            var data = await _productService.GetFilteredAsync(filter, userId);
            filter.Categories = await _categoryService.GetAllForMenuAsync();

            ViewBag.Filter = filter;

            return View(data);
        }
    }
}
