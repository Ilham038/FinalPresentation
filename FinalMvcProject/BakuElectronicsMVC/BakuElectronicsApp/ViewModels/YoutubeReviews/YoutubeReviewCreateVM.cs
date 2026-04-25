using System.ComponentModel.DataAnnotations;

namespace BakuElectronicsApp.ViewModels.YoutubeReviews
{
    public class YoutubeReviewCreateVM
    {
        [Required]
        public string Title { get; set; } = null!;

        [Required]
        public string VideoUrl { get; set; } = null!;

        [Required]
        public IFormFile Thumbnail { get; set; } = null!;
    }
}
