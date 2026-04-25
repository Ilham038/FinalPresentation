using BakuElectronicsApp.ViewModels.Installments;

namespace BakuElectronicsApp.Services.Interfaces
{
    public interface IInstallmentService
    {
        Task<IReadOnlyList<InstallmentVM>> GetAllAsync();
        Task<InstallmentDetailVM> GetByIdAsync(int id);
        Task<InstallmentEditVM> GetEditByIdAsync(int id);
        Task CreateAsync(InstallmentCreateVM model);
        Task EditAsync(InstallmentEditVM model);
        Task DeleteAsync(int id);
        Task<InstallmentUIVM?> GetUIDataAsync();
    }
}
