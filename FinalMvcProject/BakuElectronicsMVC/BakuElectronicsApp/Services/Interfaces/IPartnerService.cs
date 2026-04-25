using BakuElectronicsApp.ViewModels.Partners;

namespace BakuElectronicsApp.Services.Interfaces
{
    public interface IPartnerService
    {
        Task<IReadOnlyList<PartnerVM>> GetAllAsync();
        Task<IReadOnlyList<PartnerUIVM>> GetAllUIAsync();
        Task<PartnerDetailVM> GetByIdAsync(int id);
        Task<PartnerEditVM> GetEditByIdAsync(int id);
        Task CreateAsync(PartnerCreateVM model);
        Task EditAsync(PartnerEditVM model);
        Task DeleteAsync(int id);
    }
}
