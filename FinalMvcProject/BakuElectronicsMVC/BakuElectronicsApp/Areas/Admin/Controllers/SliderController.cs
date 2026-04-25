using BakuElectronicsApp.Helpers.Constants;
using BakuElectronicsApp.Services.Interfaces;
using BakuElectronicsApp.ViewModels.Sliders;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BakuElectronicsApp.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = $"{Role.SuperAdmin},{Role.Admin}")]
    public class SliderController : Controller
    {
        private readonly ISliderService _sliderService;

        public SliderController(ISliderService sliderService)
        {
            _sliderService = sliderService;
        }

        public async Task<IActionResult> Index()
        {
            var data = await _sliderService.GetAllAsync();
            return View(data);
        }

        public async Task<IActionResult> Detail(int id)
        {
            var vm = await _sliderService.GetByIdAsync(id);
            return View(vm);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SliderCreateVM vm)
        {
            if (!ModelState.IsValid) return View(vm);

            await _sliderService.CreateAsync(vm);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var vm = await _sliderService.GetEditAsync(id);
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(SliderEditVM vm)
        {
            if (!ModelState.IsValid) return View(vm);

            await _sliderService.EditAsync(vm);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost("Admin/Slider/Delete/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            await _sliderService.DeleteAsync(id);
            return Ok();
        }
    }
}
