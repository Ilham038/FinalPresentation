using BakuElectronicsApp.Helpers.Constants;
using BakuElectronicsApp.Services.Interfaces;
using BakuElectronicsApp.ViewModels.CorporateSales;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BakuElectronicsApp.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = $"{Role.SuperAdmin},{Role.Admin}")]
    public class CorporateSalesController : Controller
    {
        private readonly ICorporateSalesService _service;

        public CorporateSalesController(ICorporateSalesService service)
        {
            _service = service;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.Exists = await _service.ExistsAsync();
            var data = await _service.GetAllAsync();
            return View(data);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CorporateSalesCreateVM model)
        {
            if (!ModelState.IsValid) return View(model);

            try
            {
                await _service.CreateAsync(model);
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(model);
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
        public async Task<IActionResult> Edit(CorporateSalesEditVM model)
        {
            if (!ModelState.IsValid) return View(model);

            try
            {
                await _service.EditAsync(model);
                return RedirectToAction(nameof(Index));
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        [HttpPost("Admin/CorporateSales/Delete/{id}")]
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

        public IActionResult CreatePhone(int corporateSalesId)
        {
            return View(new CorporateSalesPhoneCreateVM
            {
                CorporateSalesId = corporateSalesId
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreatePhone(CorporateSalesPhoneCreateVM model)
        {
            if (!ModelState.IsValid) return View(model);

            try
            {
                await _service.CreatePhoneAsync(model);
                return RedirectToAction(nameof(Detail), new { id = model.CorporateSalesId });
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(nameof(model.PhoneNumber), ex.Message);
                return View(model);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        public async Task<IActionResult> EditPhone(int id)
        {
            try
            {
                var data = await _service.GetPhoneEditByIdAsync(id);
                return View(data);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditPhone(CorporateSalesPhoneEditVM model)
        {
            if (!ModelState.IsValid) return View(model);

            try
            {
                await _service.EditPhoneAsync(model);
                return RedirectToAction(nameof(Detail), new { id = model.CorporateSalesId });
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(nameof(model.PhoneNumber), ex.Message);
                return View(model);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        [HttpPost("Admin/CorporateSales/DeletePhone/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeletePhone(int id)
        {
            try
            {
                await _service.DeletePhoneAsync(id);
                return Ok();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        public IActionResult CreateEmail(int corporateSalesId)
        {
            return View(new CorporateSalesEmailCreateVM
            {
                CorporateSalesId = corporateSalesId
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateEmail(CorporateSalesEmailCreateVM model)
        {
            if (!ModelState.IsValid) return View(model);

            try
            {
                await _service.CreateEmailAsync(model);
                return RedirectToAction(nameof(Detail), new { id = model.CorporateSalesId });
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(nameof(model.Email), ex.Message);
                return View(model);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        public async Task<IActionResult> EditEmail(int id)
        {
            try
            {
                var data = await _service.GetEmailEditByIdAsync(id);
                return View(data);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditEmail(CorporateSalesEmailEditVM model)
        {
            if (!ModelState.IsValid) return View(model);

            try
            {
                await _service.EditEmailAsync(model);
                return RedirectToAction(nameof(Detail), new { id = model.CorporateSalesId });
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(nameof(model.Email), ex.Message);
                return View(model);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        [HttpPost("Admin/CorporateSales/DeleteEmail/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteEmail(int id)
        {
            try
            {
                await _service.DeleteEmailAsync(id);
                return Ok();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }
    }
}
