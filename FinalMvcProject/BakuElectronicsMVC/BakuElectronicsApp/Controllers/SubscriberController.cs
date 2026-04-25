using BakuElectronicsApp.Services.Interfaces;
using BakuElectronicsApp.ViewModels.Subscribers;
using Microsoft.AspNetCore.Mvc;

namespace BakuElectronicsApp.Controllers
{
    public class SubscriberController : Controller
    {
        private readonly ISubscriberService _subscriberService;

        public SubscriberController(ISubscriberService subscriberService)
        {
            _subscriberService = subscriberService;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Subscribe(SubscribeCreateVM vm)
        {
            if (!ModelState.IsValid)
            {
                string errorMessage = ModelState.Values
                    .SelectMany(x => x.Errors)
                    .Select(x => x.ErrorMessage)
                    .FirstOrDefault() ?? "Invalid request.";

                return BadRequest(new
                {
                    success = false,
                    message = errorMessage
                });
            }

            try
            {
                await _subscriberService.SubscribeAsync(vm);

                return Ok(new
                {
                    success = true,
                    message = "Subscription completed successfully."
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }
    }
}
