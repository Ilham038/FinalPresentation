namespace BakuElectronicsApp.ViewModels.YoutubeReviews
{
    public class YoutubeReviewDetailVM
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public string ThumbnailPath { get; set; } = null!;
        public string VideoUrl { get; set; } = null!;
        public DateTime CreateDate { get; set; }
    }
}
