using System.ComponentModel.DataAnnotations;

namespace BakuElectronicsApp.ViewModels.BuyerProtections
{
    public class BuyerProtectionCreateVM
    {
        [Required(ErrorMessage = "Banner image is required.")]
        public IFormFile Photo { get; set; } = null!;

        [Required(ErrorMessage = "Title is required.")]
        public string Title { get; set; } = null!;

        [Required(ErrorMessage = "Content is required.")]
        public string ContentHtml { get; set; } = null!;
    }
}
