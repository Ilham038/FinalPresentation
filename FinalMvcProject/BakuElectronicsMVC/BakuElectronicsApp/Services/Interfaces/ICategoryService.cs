using BakuElectronicsApp.ViewModels.Categories;

namespace BakuElectronicsApp.Services.Interfaces
{
    public interface ICategoryService
    {
        Task<IReadOnlyList<CategoryVM>> GetAllAsync();
        Task<IReadOnlyList<CategoryUIVM>> GetAllForMenuAsync();
        Task<CategoryDetailVM> GetByIdAsync(int id);
        Task<CategoryEditVM> GetEditModelAsync(int id);
        Task CreateAsync(CategoryCreateVM vm);
        Task EditAsync(CategoryEditVM vm);
        Task DeleteAsync(int id);
    }
}
