using BakuElectronicsApp.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BakuElectronicsApp.Controllers
{
    public class NewsController : Controller
    {
        private readonly INewsService _service;

        public NewsController(INewsService service)
        {
            _service = service;
        }

        public async Task<IActionResult> Index(int page = 1)
        {
            const int take = 6;
            var data = await _service.GetPublishedPaginatedAsync(page, take);
            return View(data);
        }
    }
}
