using BakuElectronicsApp.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BakuElectronicsApp.Controllers
{
    public class PartnersController : Controller
    {
        private readonly IPartnerService _service;

        public PartnersController(IPartnerService service)
        {
            _service = service;
        }

        public async Task<IActionResult> Index()
        {
            var model = await _service.GetAllUIAsync();
            return View(model);
        }
    }
}
