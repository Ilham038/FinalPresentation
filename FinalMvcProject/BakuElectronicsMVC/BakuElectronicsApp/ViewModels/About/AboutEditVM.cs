using System.ComponentModel.DataAnnotations;

namespace BakuElectronicsApp.ViewModels.About
{
    public class AboutEditVM
    {
        public int Id { get; set; }

        public string? ExistingImage { get; set; }

        public IFormFile? Photo { get; set; }

        [Required(ErrorMessage = "Paragraph 1 is required.")]
        public string Paragraph1 { get; set; } = null!;

        [Required(ErrorMessage = "Paragraph 2 is required.")]
        public string Paragraph2 { get; set; } = null!;

        [Required(ErrorMessage = "Paragraph 3 is required.")]
        public string Paragraph3 { get; set; } = null!;
    }
}
