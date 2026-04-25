namespace BakuElectronicsApp.Models
{
    public class News : BaseEntity
    {
        public string Title { get; set; }
        public string Slug { get; set; }
        public string Subtitle { get; set; }
        public string CoverImage { get; set; }
        public string Description { get; set; }
        public DateTime PublishedDate { get; set; }
        public bool IsPublished { get; set; }
    }
}
