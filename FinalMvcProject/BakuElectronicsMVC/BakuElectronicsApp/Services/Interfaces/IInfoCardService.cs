using BakuElectronicsApp.ViewModels.InfoCards;

namespace BakuElectronicsApp.Services.Interfaces
{
    public interface IInfoCardService
    {
        Task<IReadOnlyList<InfoCardVM>> GetAllAsync();
        Task<IReadOnlyList<InfoCardUIVM>> GetAllUIAsync();
        Task CreateAsync(InfoCardCreateVM vm);
        Task<InfoCardDetailVM> GetByIdAsync(int id);
        Task<InfoCardEditVM> GetEditAsync(int id);
        Task EditAsync(InfoCardEditVM vm);
        Task DeleteAsync(int id);
    }
}
