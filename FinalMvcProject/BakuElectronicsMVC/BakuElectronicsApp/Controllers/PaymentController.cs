using BakuElectronicsApp.Data;
using BakuElectronicsApp.Models;
using BakuElectronicsApp.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Text;

namespace BakuElectronicsApp.Controllers
{
    public class PaymentController : Controller
    {
        private readonly IPaymentService _paymentService;
        private readonly IBasketService _basketService;
        private readonly UserManager<AppUser> _userManager;
        private readonly AppDbContext _context;

        public PaymentController(
            IPaymentService paymentService,
            IBasketService basketService,
            UserManager<AppUser> userManager,
            AppDbContext context)
        {
            _paymentService = paymentService;
            _basketService = basketService;
            _userManager = userManager;
            _context = context;
        }

        [Authorize]
        public async Task<IActionResult> Success(int orderId)
        {
            var user = await _userManager.GetUserAsync(User)
                ?? throw new UnauthorizedAccessException();

            var basketItems = _context.BasketItems.Where(x => x.AppUserId == user.Id);
            _context.BasketItems.RemoveRange(basketItems);
            await _context.SaveChangesAsync();

            ViewBag.OrderId = orderId;
            return View();
        }

        [Authorize]
        public IActionResult Cancel(int orderId)
        {
            ViewBag.OrderId = orderId;
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [Route("Payment/Webhook")]
        public async Task<IActionResult> Webhook()
        {
            Request.EnableBuffering();

            string json;
            using (var reader = new StreamReader(Request.Body, Encoding.UTF8, leaveOpen: true))
            {
                json = await reader.ReadToEndAsync();
                Request.Body.Position = 0;
            }

            var signatureHeader = Request.Headers["Stripe-Signature"].ToString();

            try
            {
                await _paymentService.HandleWebhookAsync(json, signatureHeader);
                return Ok();
            }
            catch
            {
                return BadRequest();
            }
        }
    }
}
