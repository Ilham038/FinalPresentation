using BakuElectronicsApp.ViewModels.Sliders;

namespace BakuElectronicsApp.Services.Interfaces
{
    public interface ISliderService
    {
        Task<IReadOnlyList<SliderVM>> GetAllAsync();
        Task<IReadOnlyList<SliderUIVM>> GetAllUIAsync();
        Task<SliderDetailVM> GetByIdAsync(int id);
        Task CreateAsync(SliderCreateVM vm);
        Task<SliderEditVM> GetEditAsync(int id);
        Task EditAsync(SliderEditVM vm);
        Task DeleteAsync(int id);
    }
}
