using BakuElectronicsApp.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BakuElectronicsApp.Controllers
{
    public class ShopsController : Controller
    {
        private readonly IShopService _service;

        public ShopsController(IShopService service)
        {
            _service = service;
        }

        public async Task<IActionResult> Index(string? region)
        {
            var model = await _service.GetShopsPageDataAsync(region);
            return View(model);
        }
    }
}
