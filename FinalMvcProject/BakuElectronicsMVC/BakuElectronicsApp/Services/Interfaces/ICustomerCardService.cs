using BakuElectronicsApp.ViewModels.CustomerCards;

namespace BakuElectronicsApp.Services.Interfaces
{
    public interface ICustomerCardService
    {
        Task<IReadOnlyList<CustomerCardVM>> GetAllAsync();
        Task<bool> ExistsAsync();
        Task<CustomerCardDetailVM> GetByIdAsync(int id);
        Task<CustomerCardEditVM> GetEditByIdAsync(int id);
        Task<CustomerCardUIVM?> GetUIAsync();
        Task CreateAsync(CustomerCardCreateVM model);
        Task EditAsync(CustomerCardEditVM model);
        Task DeleteAsync(int id);
    }
}
