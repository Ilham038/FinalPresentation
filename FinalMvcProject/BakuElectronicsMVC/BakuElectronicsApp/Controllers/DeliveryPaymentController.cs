using BakuElectronicsApp.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BakuElectronicsApp.Controllers
{
    public class DeliveryPaymentController : Controller
    {
        private readonly IDeliveryPaymentService _service;

        public DeliveryPaymentController(IDeliveryPaymentService service)
        {
            _service = service;
        }

        public async Task<IActionResult> Index()
        {
            var vm = await _service.GetPageAsync();
            return View(vm);
        }
    }
}
