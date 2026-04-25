using BakuElectronicsApp.ViewModels.Wishlists;

namespace BakuElectronicsApp.Services.Interfaces
{
    public interface IWishlistService
    {
        Task<WishlistVM> GetAllAsync(string userId);
        Task AddAsync(string userId, int productId);
        Task RemoveAsync(string userId, int productId);
        Task ToggleAsync(string userId, int productId);
        Task<bool> IsInWishlistAsync(string userId, int productId);
        Task<int> GetCountAsync(string userId);
    }
}
