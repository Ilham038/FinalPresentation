using System.ComponentModel.DataAnnotations;

namespace BakuElectronicsApp.ViewModels.YoutubeReviews
{
    public class YoutubeReviewEditVM
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = null!;

        [Required]
        public string VideoUrl { get; set; } = null!;

        public string ExistingThumbnail { get; set; } = null!;

        public IFormFile? Thumbnail { get; set; }
    }
}
