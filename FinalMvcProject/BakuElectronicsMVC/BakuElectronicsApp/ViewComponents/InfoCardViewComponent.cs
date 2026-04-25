using BakuElectronicsApp.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BakuElectronicsApp.ViewComponents
{
    public class InfoCardViewComponent : ViewComponent
    {
        private readonly IInfoCardService _service;

        public InfoCardViewComponent(IInfoCardService service)
        {
            _service = service;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var cards = await _service.GetAllUIAsync();
            return View(cards);
        }
    }
}
