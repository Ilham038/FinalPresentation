using BakuElectronicsApp.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BakuElectronicsApp.ViewComponents
{
    public class YoutubeReviewViewComponent : ViewComponent
    {
        private readonly IYoutubeReviewService _service;

        public YoutubeReviewViewComponent(IYoutubeReviewService service)
        {
            _service = service;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var data = await _service.GetAllUIAsync();
            return View(data);
        }
    }
}
