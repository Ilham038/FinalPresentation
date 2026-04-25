using BakuElectronicsApp.ViewModels.Guarantees;

namespace BakuElectronicsApp.Services.Interfaces
{
    public interface IGuaranteeService
    {
        Task<IReadOnlyList<GuaranteePageVM>> GetAllAsync();
        Task<bool> ExistsAsync();
        Task<GuaranteePageDetailVM> GetByIdAsync(int id);
        Task<GuaranteePageEditVM> GetEditByIdAsync(int id);
        Task<GuaranteeUIVM?> GetUIAsync();

        Task CreateAsync(GuaranteePageCreateVM model);
        Task EditAsync(GuaranteePageEditVM model);
        Task DeleteAsync(int id);

        Task CreateItemAsync(GuaranteeItemCreateVM model);
        Task<GuaranteeItemEditVM> GetItemEditByIdAsync(int id);
        Task EditItemAsync(GuaranteeItemEditVM model);
        Task DeleteItemAsync(int id);
    }
}
