using BakuElectronicsApp.Services.Interfaces;
using BakuElectronicsApp.ViewModels.Guarantees;
using Microsoft.AspNetCore.Mvc;

namespace BakuElectronicsApp.Controllers
{
    public class GuaranteeController : Controller
    {
        private readonly IGuaranteeService _service;

        public GuaranteeController(IGuaranteeService service)
        {
            _service = service;
        }
        
        public async Task<IActionResult> Index()
        {
            var model = await _service.GetUIAsync();

            if (model is null)
                return View(new GuaranteeUIVM());

            return View(model);
        }
    }
}
