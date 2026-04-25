using BakuElectronicsApp.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BakuElectronicsApp.Controllers
{
    public class AboutController : Controller
    {
        private readonly IAboutService _service;

        public AboutController(IAboutService service)
        {
            _service = service;
        }

        public async Task<IActionResult> Index()
        {
            var vm = await _service.GetAsync();
            return View(vm);
        }
    }
}
