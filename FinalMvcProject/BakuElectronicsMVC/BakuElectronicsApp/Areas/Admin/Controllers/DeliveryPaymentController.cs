using BakuElectronicsApp.Helpers.Constants;
using BakuElectronicsApp.Services.Interfaces;
using BakuElectronicsApp.ViewModels.DeliveryPayments;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BakuElectronicsApp.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = $"{Role.SuperAdmin},{Role.Admin}")]
    public class DeliveryPaymentController : Controller
    {
        private readonly IDeliveryPaymentService _service;

        public DeliveryPaymentController(IDeliveryPaymentService service)
        {
            _service = service;
        }

        public async Task<IActionResult> Index()
        {
            var data = await _service.GetAllItemsAsync();
            return View(data);
        }

        public async Task<IActionResult> Detail(int id)
        {
            try
            {
                var data = await _service.GetItemByIdAsync(id);
                return View(data);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        public async Task<IActionResult> EditPage()
        {
            var vm = await _service.GetPageForEditAsync();
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditPage(DeliveryPaymentPageEditVM vm)
        {
            if (!ModelState.IsValid)
                return View(vm);

            await _service.UpdatePageAsync(vm);
            return RedirectToAction(nameof(EditPage));
        }

        public IActionResult Create()
        {
            return View(new DeliveryPaymentItemCreateVM());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DeliveryPaymentItemCreateVM vm)
        {
            if (!ModelState.IsValid)
                return View(vm);

            await _service.CreateItemAsync(vm);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var vm = await _service.GetItemForEditAsync(id);
                return View(vm);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(DeliveryPaymentItemEditVM vm)
        {
            if (!ModelState.IsValid)
                return View(vm);

            try
            {
                await _service.EditItemAsync(vm);
                return RedirectToAction(nameof(Index));
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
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
