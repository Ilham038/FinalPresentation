using BakuElectronicsApp.ViewModels.YoutubeReviews;

namespace BakuElectronicsApp.Services.Interfaces
{
    public interface IYoutubeReviewService
    {
        Task<IReadOnlyList<YoutubeReviewUIVM>> GetAllUIAsync();
        Task<IReadOnlyList<YoutubeReviewVM>> GetAllAsync();
        Task<YoutubeReviewDetailVM> GetByIdAsync(int id);
        Task CreateAsync(YoutubeReviewCreateVM vm);
        Task<YoutubeReviewEditVM> GetEditAsync(int id);
        Task EditAsync(YoutubeReviewEditVM vm);
        Task DeleteAsync(int id);
    }
}
