using BakuElectronicsApp.Helpers.Constants;
using BakuElectronicsApp.Services.Interfaces;
using BakuElectronicsApp.ViewModels.About;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BakuElectronicsApp.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = $"{Role.SuperAdmin},{Role.Admin}")]
    public class AboutController : Controller
    {
        private readonly IAboutService _service;

        public AboutController(IAboutService service)
        {
            _service = service;
        }

        public async Task<IActionResult> Edit()
        {
            var vm = await _service.GetForEditAsync();
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(AboutEditVM vm)
        {
            if (!ModelState.IsValid)
                return View(vm);

            await _service.UpdateAsync(vm);

            TempData["AboutSuccess"] = "About page updated successfully.";
            return RedirectToAction(nameof(Edit));
        }
    }
}
