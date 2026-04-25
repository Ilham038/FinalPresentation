using BakuElectronicsApp.ViewModels.Campaigns;

namespace BakuElectronicsApp.Services.Interfaces
{
    public interface ICampaignService
    {
        Task<IReadOnlyList<CampaignVM>> GetAllAsync();
        Task<IReadOnlyList<CampaignVM>> GetActiveAsync();
        Task<IReadOnlyList<CampaignVM>> GetExpiredAsync();
        Task<IReadOnlyList<CampaignUIVM>> GetAllActiveUIAsync();
        Task<CampaignDetailVM> GetByIdAsync(int id);
        Task<CampaignEditVM> GetEditByIdAsync(int id);
        Task CreateAsync(CampaignCreateVM vm);
        Task EditAsync(CampaignEditVM vm);
        Task DeleteAsync(int id);
        Task DeleteAllExpiredAsync();
        Task<IReadOnlyList<CampaignVM>> GetScheduledAsync();
    }
}
