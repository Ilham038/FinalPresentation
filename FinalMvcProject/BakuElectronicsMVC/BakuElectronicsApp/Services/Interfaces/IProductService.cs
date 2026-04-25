using BakuElectronicsApp.ViewModels.Common;
using BakuElectronicsApp.ViewModels.Products;

namespace BakuElectronicsApp.Services.Interfaces
{
    public interface IProductService
    {
        Task<IReadOnlyList<ProductVM>> GetAllAsync();
        Task<ProductDetailVM> GetByIdAsync(int id, string? userId = null);
        Task<ProductDetailVM> GetBySlugAsync(string slug, string? userId = null);
        Task<ProductEditVM> GetEditModelAsync(int id);

        Task<PaginatedResponse<ProductCardVM>> GetFilteredAsync(ProductFilterVM filter, string? userId = null);

        Task<IReadOnlyList<ProductCardVM>> GetBestSellerProductsAsync(string? userId = null);
        Task<IReadOnlyList<ProductCardVM>> GetSpecialOfferProductsAsync(int? categoryId = null, string? userId = null);
        Task<IReadOnlyList<ProductCardVM>> GetPreOrderProductsAsync(string? userId = null);
        Task<IReadOnlyList<ProductCardVM>> SearchAsync(string? searchText, string? userId = null);

        Task CreateAsync(ProductCreateVM vm);
        Task EditAsync(ProductEditVM vm);
        Task DeleteAsync(int id);

        Task DeleteImageAsync(int imageId);
    }
}
