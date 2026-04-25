using BakuElectronicsApp.ViewModels.Basket;

namespace BakuElectronicsApp.Services.Interfaces
{
    public interface IBasketService
    {
        Task<BasketVM> GetBasketAsync(string userId);
        Task AddAsync(string userId, int productId);
        Task IncreaseAsync(string userId, int productId);
        Task DecreaseAsync(string userId, int productId);
        Task RemoveAsync(string userId, int productId);
        Task<int> GetCountAsync(string userId);
    }
}
