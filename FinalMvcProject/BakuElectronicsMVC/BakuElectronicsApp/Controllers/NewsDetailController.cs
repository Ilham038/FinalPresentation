using BakuElectronicsApp.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BakuElectronicsApp.Controllers
{
    public class NewsDetailController : Controller
    {
        private readonly INewsService _service;

        public NewsDetailController(INewsService service)
        {
            _service = service;
        }

        public async Task<IActionResult> Index(string slug)
        {
            if (string.IsNullOrWhiteSpace(slug))
                return NotFound();

            try
            {
                var data = await _service.GetPublishedDetailBySlugAsync(slug);
                return View(data);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }
    }
}
