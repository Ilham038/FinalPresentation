namespace BakuElectronicsApp.Models
{
    public class YoutubeReview : BaseEntity
    {
        public string Title { get; set; } = null!;
        public string ThumbnailPath { get; set; } = null!;
        public string VideoUrl { get; set; } = null!;
    }
}
