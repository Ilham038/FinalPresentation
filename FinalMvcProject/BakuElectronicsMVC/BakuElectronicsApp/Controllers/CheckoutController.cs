using BakuElectronicsApp.Models;
using BakuElectronicsApp.Services.Interfaces;
using BakuElectronicsApp.ViewModels.Orders;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace BakuElectronicsApp.Controllers
{
    [Authorize]
    public class CheckoutController : Controller
    {
        private readonly IOrderService _orderService;
        private readonly UserManager<AppUser> _userManager;
        private readonly IPaymentService _paymentService;

        public CheckoutController(
            IOrderService orderService,
            UserManager<AppUser> userManager,
            IPaymentService paymentService)
        {
            _orderService = orderService;
            _userManager = userManager;
            _paymentService = paymentService;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User)
                ?? throw new UnauthorizedAccessException();

            var summary = await _orderService.GetCheckoutSummaryAsync(user.Id);

            if (summary.IsEmpty)
                return RedirectToAction("Index", "Basket");

            CheckoutPageVM vm = new()
            {
                Summary = summary,
                Form = new CheckoutCreateVM
                {
                    FullName = user.FullName ?? string.Empty,
                    Email = user.Email ?? string.Empty,
                    PhoneNumber = user.PhoneNumber ?? string.Empty
                }
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(CheckoutPageVM vm)
        {
            var user = await _userManager.GetUserAsync(User)
                ?? throw new UnauthorizedAccessException();

            vm.Summary = await _orderService.GetCheckoutSummaryAsync(user.Id);

            if (vm.Summary.IsEmpty)
                return RedirectToAction("Index", "Basket");

            if (!ModelState.IsValid)
                return View(vm);

            try
            {
                int orderId = await _orderService.CreateOrderAsync(user.Id, vm.Form, clearBasket: false);
                string checkoutUrl = await _paymentService.CreateCheckoutSessionAsync(orderId);
                return Redirect(checkoutUrl);
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(vm);
            }
        }
    }
}
