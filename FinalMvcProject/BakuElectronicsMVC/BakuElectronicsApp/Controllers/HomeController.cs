using Microsoft.AspNetCore.Mvc;

namespace BakuElectronicsApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            _logger.LogInformation("Entered the Index page");
            return View();
        }
    }
}
