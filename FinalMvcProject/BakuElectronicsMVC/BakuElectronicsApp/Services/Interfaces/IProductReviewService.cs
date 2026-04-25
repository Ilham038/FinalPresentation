using BakuElectronicsApp.ViewModels.Products;

namespace BakuElectronicsApp.Services.Interfaces
{
    public interface IProductReviewService
    {
        Task CreateAsync(string userId, ProductReviewCreateVM vm);
    }
}
