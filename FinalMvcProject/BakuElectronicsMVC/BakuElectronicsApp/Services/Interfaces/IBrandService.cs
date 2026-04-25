using BakuElectronicsApp.ViewModels.Brands;

namespace BakuElectronicsApp.Services.Interfaces
{
    public interface IBrandService
    {
        Task<IReadOnlyList<BrandVM>> GetAllAsync();
        Task<IReadOnlyList<BrandUIVM>> GetAllUIAsync();
        Task<BrandDetailVM> GetByIdAsync(int id);
        Task CreateAsync(BrandCreateVM vm);
        Task<BrandEditVM> GetEditAsync(int id);
        Task EditAsync(BrandEditVM vm);
        Task DeleteAsync(int id);
    }
}
