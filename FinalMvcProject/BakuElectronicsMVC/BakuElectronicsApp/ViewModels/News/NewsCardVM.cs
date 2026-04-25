namespace BakuElectronicsApp.ViewModels.News
{
    public class NewsCardVM
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Subtitle { get; set; }
        public string CoverImage { get; set; }
        public string Slug { get; set; }
        public DateTime PublishedDate { get; set; }
    }
}
