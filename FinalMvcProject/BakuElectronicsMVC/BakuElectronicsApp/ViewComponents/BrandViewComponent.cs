using BakuElectronicsApp.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BakuElectronicsApp.ViewComponents
{
    public class BrandViewComponent : ViewComponent
    {
        private readonly IBrandService _service;
        public BrandViewComponent(IBrandService service) => _service = service;

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var data = await _service.GetAllUIAsync();
            return View(data);
        }
    }
}
