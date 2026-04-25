using BakuElectronicsApp.Helpers.Constants;
using BakuElectronicsApp.Services.Interfaces;
using BakuElectronicsApp.ViewModels.Campaigns;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BakuElectronicsApp.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = $"{Role.SuperAdmin},{Role.Admin}")]
    public class CampaignController : Controller
    {
        private readonly ICampaignService _service;

        public CampaignController(ICampaignService service)
        {
            _service = service;
        }

        public async Task<IActionResult> Index()
        {
            var data = await _service.GetActiveAsync();
            return View(data);
        }

        public async Task<IActionResult> Expired()
        {
            var data = await _service.GetExpiredAsync();
            return View(data);
        }

        public async Task<IActionResult> Scheduled()
        {
            var data = await _service.GetScheduledAsync();
            return View(data);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CampaignCreateVM vm)
        {
            if (!ModelState.IsValid) return View(vm);

            try
            {
                await _service.CreateAsync(vm);
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(vm);
            }
        }

        public async Task<IActionResult> Detail(int id)
        {
            try
            {
                var data = await _service.GetByIdAsync(id);
                return View(data);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var data = await _service.GetEditByIdAsync(id);
                return View(data);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(CampaignEditVM vm)
        {
            if (!ModelState.IsValid) return View(vm);

            try
            {
                await _service.EditAsync(vm);
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(vm);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        [HttpPost("Admin/Campaign/Delete/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _service.DeleteAsync(id);
                return Ok();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        [HttpPost("Admin/Campaign/DeleteAllExpired")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteAllExpired()
        {
            await _service.DeleteAllExpiredAsync();
            return Ok();
        }
    }
}
