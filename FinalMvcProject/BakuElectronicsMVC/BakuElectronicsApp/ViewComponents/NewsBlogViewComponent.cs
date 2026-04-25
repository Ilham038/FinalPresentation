using BakuElectronicsApp.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BakuElectronicsApp.ViewComponents
{
    public class NewsBlogViewComponent : ViewComponent
    {
        private readonly INewsService _newsService;

        public NewsBlogViewComponent(INewsService newsService)
        {
            _newsService = newsService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var data = await _newsService.GetLatestPublishedAsync(2);
            return View(data);
        }
    }
}
