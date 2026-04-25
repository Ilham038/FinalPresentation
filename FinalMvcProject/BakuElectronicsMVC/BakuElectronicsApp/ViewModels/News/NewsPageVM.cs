namespace BakuElectronicsApp.ViewModels.News
{
    public class NewsPageVM
    {
        public IReadOnlyList<NewsCardVM> Items { get; set; } = [];
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
    }
}
