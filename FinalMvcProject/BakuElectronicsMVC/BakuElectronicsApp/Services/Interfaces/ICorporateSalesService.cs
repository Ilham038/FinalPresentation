using BakuElectronicsApp.ViewModels.CorporateSales;

namespace BakuElectronicsApp.Services.Interfaces
{
    public interface ICorporateSalesService
    {
        Task<IReadOnlyList<CorporateSalesVM>> GetAllAsync();
        Task<CorporateSalesDetailVM> GetByIdAsync(int id);
        Task<CorporateSalesEditVM> GetEditByIdAsync(int id);
        Task<CorporateSalesUIVM?> GetUIAsync();

        Task CreateAsync(CorporateSalesCreateVM model);
        Task EditAsync(CorporateSalesEditVM model);
        Task DeleteAsync(int id);

        Task CreatePhoneAsync(CorporateSalesPhoneCreateVM model);
        Task<CorporateSalesPhoneEditVM> GetPhoneEditByIdAsync(int id);
        Task EditPhoneAsync(CorporateSalesPhoneEditVM model);
        Task DeletePhoneAsync(int id);

        Task CreateEmailAsync(CorporateSalesEmailCreateVM model);
        Task<CorporateSalesEmailEditVM> GetEmailEditByIdAsync(int id);
        Task EditEmailAsync(CorporateSalesEmailEditVM model);
        Task DeleteEmailAsync(int id);

        Task<bool> ExistsAsync();
    }
}
