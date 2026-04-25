using BakuElectronicsApp.ViewModels.About;

namespace BakuElectronicsApp.Services.Interfaces
{
    public interface IAboutService
    {
        Task<AboutUIVM> GetAsync();
        Task<AboutEditVM> GetForEditAsync();
        Task UpdateAsync(AboutEditVM vm);
    }
}
