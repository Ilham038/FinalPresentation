using BakuElectronicsApp.Helpers.Constants;
using BakuElectronicsApp.Services.Interfaces;
using BakuElectronicsApp.ViewModels.Guarantees;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BakuElectronicsApp.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = $"{Role.SuperAdmin},{Role.Admin}")]
    public class GuaranteeController : Controller
    {
        private readonly IGuaranteeService _service;

        public GuaranteeController(IGuaranteeService service)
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
        public async Task<IActionResult> Create(GuaranteePageCreateVM model)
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
        public async Task<IActionResult> Edit(GuaranteePageEditVM model)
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

        [HttpPost("Admin/Guarantee/Delete/{id}")]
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

        public IActionResult CreateItem(int guaranteePageId)
        {
            return View(new GuaranteeItemCreateVM
            {
                GuaranteePageId = guaranteePageId,
                Order = 1
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateItem(GuaranteeItemCreateVM model)
        {
            if (!ModelState.IsValid) return View(model);

            try
            {
                await _service.CreateItemAsync(model);
                return RedirectToAction(nameof(Detail), new { id = model.GuaranteePageId });
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        public async Task<IActionResult> EditItem(int id)
        {
            try
            {
                var data = await _service.GetItemEditByIdAsync(id);
                return View(data);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditItem(GuaranteeItemEditVM model)
        {
            if (!ModelState.IsValid) return View(model);

            try
            {
                await _service.EditItemAsync(model);
                return RedirectToAction(nameof(Detail), new { id = model.GuaranteePageId });
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        [HttpPost("Admin/Guarantee/DeleteItem/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteItem(int id)
        {
            try
            {
                await _service.DeleteItemAsync(id);
                return Ok();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }
    }
}
