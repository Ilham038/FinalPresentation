using BakuElectronicsApp.ViewModels.BuyerProtections;

namespace BakuElectronicsApp.Services.Interfaces
{
    public interface IBuyerProtectionService
    {
        Task<IReadOnlyList<BuyerProtectionVM>> GetAllAsync();
        Task<bool> ExistsAsync();
        Task<BuyerProtectionDetailVM> GetByIdAsync(int id);
        Task<BuyerProtectionEditVM> GetEditByIdAsync(int id);
        Task<BuyerProtectionUIVM?> GetUIAsync();
        Task CreateAsync(BuyerProtectionCreateVM model);
        Task EditAsync(BuyerProtectionEditVM model);
        Task DeleteAsync(int id);
    }
}
