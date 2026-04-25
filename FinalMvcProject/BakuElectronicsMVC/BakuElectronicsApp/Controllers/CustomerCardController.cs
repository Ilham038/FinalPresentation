using BakuElectronicsApp.Services.Interfaces;
using BakuElectronicsApp.ViewModels.CustomerCards;
using Microsoft.AspNetCore.Mvc;

namespace BakuElectronicsApp.Controllers
{
    public class CustomerCardController : Controller
    {
        private readonly ICustomerCardService _service;

        public CustomerCardController(ICustomerCardService service)
        {
            _service = service;
        }

        public async Task<IActionResult> Index()
        {
            var model = await _service.GetUIAsync();

            if (model is null)
                return View(new CustomerCardUIVM());

            return View(model);
        }
    }
}
