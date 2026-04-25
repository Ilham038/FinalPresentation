using BakuElectronicsApp.Helpers.Constants;
using BakuElectronicsApp.ViewModels.Orders;

namespace BakuElectronicsApp.Services.Interfaces
{
    public interface IOrderService
    {
        Task<CheckoutSummaryVM> GetCheckoutSummaryAsync(string userId);
        Task<int> CreateOrderAsync(string userId, CheckoutCreateVM vm, bool clearBasket = true);
        Task<bool> HasUserPurchasedProductAsync(string userId, int productId);

        Task<IReadOnlyList<OrderVM>> GetAllOrdersAsync();
        Task<OrderDetailVM> GetOrderByIdAsync(int id);
        Task ChangeStatusAsync(int id, OrderStatus status);

        Task<OrderDetailVM> GetOrderForPaymentAsync(int orderId);
        Task MarkAsPaidAsync(int orderId);

        Task<IReadOnlyList<OrderHistoryItemVM>> GetUserOrdersAsync(string userId);
        Task<OrderHistoryDetailVM> GetUserOrderDetailAsync(string userId, int orderId);
    }
}
