using BakuElectronicsApp.Models;
using BakuElectronicsApp.ViewModels.News;

namespace BakuElectronicsApp.Services.Interfaces
{
    public interface INewsService
    {
        Task<IReadOnlyList<NewsVM>> GetAllAsync();
        Task<NewsDetailVM> GetByIdAsync(int id);
        Task CreateAsync(NewsCreateVM vm);
        Task<NewsEditVM> GetEditByIdAsync(int id);
        Task EditAsync(NewsEditVM vm);
        Task DeleteAsync(int id);

        Task<IReadOnlyList<NewsCardVM>> GetLatestPublishedAsync(int count);
        Task<NewsClientDetailVM> GetPublishedDetailBySlugAsync(string slug);

        Task<NewsPageVM> GetPublishedPaginatedAsync(int page, int take);
    }
}
