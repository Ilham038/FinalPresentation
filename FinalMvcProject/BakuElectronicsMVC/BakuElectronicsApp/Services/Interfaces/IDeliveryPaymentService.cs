using BakuElectronicsApp.ViewModels.DeliveryPayments;

namespace BakuElectronicsApp.Services.Interfaces
{
    public interface IDeliveryPaymentService
    {
        Task<DeliveryPaymentPageUIVM> GetPageAsync();

        Task<DeliveryPaymentPageEditVM> GetPageForEditAsync();
        Task UpdatePageAsync(DeliveryPaymentPageEditVM vm);

        Task<IReadOnlyList<DeliveryPaymentItemVM>> GetAllItemsAsync();
        Task<DeliveryPaymentItemDetailVM> GetItemByIdAsync(int id);
        Task<DeliveryPaymentItemEditVM> GetItemForEditAsync(int id);
        Task CreateItemAsync(DeliveryPaymentItemCreateVM vm);
        Task EditItemAsync(DeliveryPaymentItemEditVM vm);
        Task DeleteItemAsync(int id);
    }
}
