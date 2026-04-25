using BakuElectronicsApp.Services.Interfaces;
using BakuElectronicsApp.ViewModels.CorporateSales;
using Microsoft.AspNetCore.Mvc;

namespace BakuElectronicsApp.Controllers
{
    public class CorporateSalesController : Controller
    {
        private readonly ICorporateSalesService _service;

        public CorporateSalesController(ICorporateSalesService service)
        {
            _service = service;
        }

        public async Task<IActionResult> Index()
        {
            var model = await _service.GetUIAsync();

            if (model is null)
                return View(new CorporateSalesUIVM());

            return View(model);
        }
    }
}
