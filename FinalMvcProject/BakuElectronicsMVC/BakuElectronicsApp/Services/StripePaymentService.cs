using BakuElectronicsApp.Models.Settings;
using BakuElectronicsApp.Services.Interfaces;
using Microsoft.Extensions.Options;
using Stripe;
using Stripe.Checkout;

namespace BakuElectronicsApp.Services
{
    public class StripePaymentService : IPaymentService
    {
        private readonly StripeSettings _settings;
        private readonly IOrderService _orderService;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public StripePaymentService(
            IOptions<StripeSettings> options,
            IOrderService orderService,
            IHttpContextAccessor httpContextAccessor)
        {
            _settings = options.Value;
            _orderService = orderService;
            _httpContextAccessor = httpContextAccessor;

            StripeConfiguration.ApiKey = _settings.SecretKey;
        }

        public async Task<string> CreateCheckoutSessionAsync(int orderId)
        {
            var order = await _orderService.GetOrderForPaymentAsync(orderId);

            var request = _httpContextAccessor.HttpContext?.Request
                ?? throw new InvalidOperationException("HttpContext is not available.");

            string domain = $"{request.Scheme}://{request.Host}";

            var lineItems = order.Items.Select(item => new SessionLineItemOptions
            {
                PriceData = new SessionLineItemPriceDataOptions
                {
                    Currency = "azn",
                    UnitAmount = (long)(item.Price * 100),
                    ProductData = new SessionLineItemPriceDataProductDataOptions
                    {
                        Name = item.ProductName,
                        Metadata = new Dictionary<string, string>
                        {
                            { "order_id", orderId.ToString() }
                        }
                    }
                },
                Quantity = item.Count
            }).ToList();

            var options = new SessionCreateOptions
            {
                Mode = "payment",
                SuccessUrl = $"{domain}/Payment/Success?orderId={orderId}",
                CancelUrl = $"{domain}/Payment/Cancel?orderId={orderId}",
                LineItems = lineItems,
                Metadata = new Dictionary<string, string>
                {
                    { "order_id", orderId.ToString() }
                }
            };

            var service = new SessionService();
            Session session = await service.CreateAsync(options);

            return session.Url;
        }

        public async Task MarkOrderAsPaidAsync(int orderId)
        {
            await _orderService.MarkAsPaidAsync(orderId);
        }

        public async Task HandleWebhookAsync(string json, string signatureHeader)
        {
            var stripeEvent = EventUtility.ConstructEvent(
                json,
                signatureHeader,
                _settings.WebhookSecret
            );

            if (stripeEvent.Type == "checkout.session.completed")
            {
                var session = stripeEvent.Data.Object as Session;

                if (session is not null &&
                    session.Metadata is not null &&
                    session.Metadata.TryGetValue("order_id", out var orderIdValue) &&
                    int.TryParse(orderIdValue, out int orderId))
                {
                    await _orderService.MarkAsPaidAsync(orderId);
                }
            }
        }
    }
}
