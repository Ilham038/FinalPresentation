using BakuElectronicsApp.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BakuElectronicsApp.Controllers
{
    public class InstallmentController : Controller
    {
        private readonly IInstallmentService _service;

        public InstallmentController(IInstallmentService service)
        {
            _service = service;
        }

        public async Task<IActionResult> Index()
        {
            var model = await _service.GetUIDataAsync();
            return View(model);
        }
    }
}
