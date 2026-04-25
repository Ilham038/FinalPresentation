using BakuElectronicsApp.Helpers.Constants;
using BakuElectronicsApp.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BakuElectronicsApp.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = $"{Role.SuperAdmin},{Role.Admin}")]
    public class OrderController : Controller
    {
        private readonly IOrderService _orderService;

        public OrderController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        public async Task<IActionResult> Index()
        {
            var data = await _orderService.GetAllOrdersAsync();
            return View(data);
        }

        public async Task<IActionResult> Detail(int id)
        {
            try
            {
                var data = await _orderService.GetOrderByIdAsync(id);
                return View(data);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeStatus(int id, OrderStatus status)
        {
            try
            {
                await _orderService.ChangeStatusAsync(id, status);
                return RedirectToAction(nameof(Detail), new { id });
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }
    }
}
