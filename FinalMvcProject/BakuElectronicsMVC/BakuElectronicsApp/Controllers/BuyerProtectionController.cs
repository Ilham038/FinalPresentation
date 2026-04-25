using BakuElectronicsApp.Services.Interfaces;
using BakuElectronicsApp.ViewModels.BuyerProtections;
using Microsoft.AspNetCore.Mvc;

namespace BakuElectronicsApp.Controllers
{
    public class BuyerProtectionController : Controller
    {
        private readonly IBuyerProtectionService _service;

        public BuyerProtectionController(IBuyerProtectionService service)
        {
            _service = service;
        }

        public async Task<IActionResult> Index()
        {
            var model = await _service.GetUIAsync();

            if (model is null)
                return View(new BuyerProtectionUIVM());

            return View(model);
        }
    }
}
