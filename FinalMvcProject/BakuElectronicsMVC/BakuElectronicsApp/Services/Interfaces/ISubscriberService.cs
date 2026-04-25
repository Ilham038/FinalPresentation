using BakuElectronicsApp.ViewModels.Subscribers;

namespace BakuElectronicsApp.Services.Interfaces
{
    public interface ISubscriberService
    {
        Task SubscribeAsync(SubscribeCreateVM vm);
        Task<IReadOnlyList<SubscriberVM>> GetAllAsync();
        Task<SubscriberDetailVM> GetByIdAsync(int id);
        Task DeleteAsync(int id);
        Task SendEmailToAllAsync(SubscriberMailSendVM vm);
    }
}
