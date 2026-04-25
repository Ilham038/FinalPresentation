using BakuElectronicsApp.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BakuElectronicsApp.Controllers
{
    public class ShopMapController : Controller
    {
        private readonly IShopService _service;

        public ShopMapController(IShopService service)
        {
            _service = service;
        }

        public async Task<IActionResult> Index(int? id, string? region)
        {
            var model = await _service.GetShopMapPageDataAsync(id, region);
            return View(model);
        }
    }
}
