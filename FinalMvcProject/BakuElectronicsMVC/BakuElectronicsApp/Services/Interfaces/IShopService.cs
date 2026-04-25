using BakuElectronicsApp.ViewModels.Shops;

namespace BakuElectronicsApp.Services.Interfaces
{
    public interface IShopService
    {
        Task<IReadOnlyList<ShopVM>> GetAllAsync();
        Task<ShopDetailVM> GetByIdAsync(int id);
        Task<ShopEditVM> GetEditByIdAsync(int id);
        Task CreateAsync(ShopCreateVM model);
        Task EditAsync(ShopEditVM model);
        Task DeleteAsync(int id);

        Task<ShopsPageVM> GetShopsPageDataAsync(string? region);
        Task<ShopMapPageVM> GetShopMapPageDataAsync(int? id, string? region);
    }
}
