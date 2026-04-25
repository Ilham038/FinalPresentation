using BakuElectronicsApp.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BakuElectronicsApp.Controllers
{
    public class CampaignController : Controller
    {
        private readonly ICampaignService _service;

        public CampaignController(ICampaignService service)
        {
            _service = service;
        }

        public async Task<IActionResult> Index()
        {
            var data = await _service.GetAllActiveUIAsync();
            return View(data);
        }
    }
}
