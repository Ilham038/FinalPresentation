namespace BakuElectronicsApp.ViewModels.News
{
    public class NewsDetailVM
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Subtitle { get; set; }
        public string CoverImage { get; set; }
        public string Description { get; set; }
        public DateTime PublishedDate { get; set; }
        public bool IsPublished { get; set; }
        public DateTime CreateDate { get; set; }
    }
}
