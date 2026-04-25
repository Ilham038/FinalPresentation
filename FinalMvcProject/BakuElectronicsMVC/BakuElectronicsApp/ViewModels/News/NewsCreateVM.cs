using System.ComponentModel.DataAnnotations;

namespace BakuElectronicsApp.ViewModels.News
{
    public class NewsCreateVM
    {
        [Required(ErrorMessage = "Title is required.")]
        [MaxLength(200)]
        public string Title { get; set; }

        [Required(ErrorMessage = "Subtitle is required.")]
        [MaxLength(300)]
        public string Subtitle { get; set; }

        [Required(ErrorMessage = "Description is required.")]
        public string Description { get; set; }

        [Required(ErrorMessage = "Cover image is required.")]
        public IFormFile Photo { get; set; }

        [Required(ErrorMessage = "Published date is required.")]
        public DateTime PublishedDate { get; set; }

        public bool IsPublished { get; set; } = true;
    }
}
