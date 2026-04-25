using BakuElectronicsApp.ViewModels.SubCategories;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BakuElectronicsApp.Services.Interfaces
{
    public interface ISubCategoryService
    {
        Task<IReadOnlyList<SubCategoryVM>> GetAllAsync();
        Task<SubCategoryDetailVM> GetByIdAsync(int id);
        Task<SubCategoryEditVM> GetEditModelAsync(int id);
        Task CreateAsync(SubCategoryCreateVM vm);
        Task EditAsync(SubCategoryEditVM vm);
        Task DeleteAsync(int id);
        Task<IEnumerable<SelectListItem>> GetCategorySelectItemsAsync();
        Task<IEnumerable<SelectListItem>> GetSubCategorySelectItemsAsync(int? categoryId = null);
    }
}
