using System.ComponentModel.DataAnnotations;

namespace BakuElectronicsApp.ViewModels.BuyerProtections
{
    public class BuyerProtectionEditVM
    {
        public int Id { get; set; }
        public string ExistingImage { get; set; } = null!;

        public IFormFile? Photo { get; set; }

        [Required(ErrorMessage = "Title is required.")]
        public string Title { get; set; } = null!;

        [Required(ErrorMessage = "Content is required.")]
        public string ContentHtml { get; set; } = null!;
    }
}
