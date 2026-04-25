using System.ComponentModel.DataAnnotations;

namespace BakuElectronicsApp.ViewModels.Partners
{
    public class PartnerCreateVM
    {
        [Required(ErrorMessage = "Logo is required.")]
        public IFormFile Photo { get; set; } = null!;

        [Required(ErrorMessage = "Title is required.")]
        public string Title { get; set; } = null!;

        [Required(ErrorMessage = "Description is required.")]
        public string Description { get; set; } = null!;

        [Required(ErrorMessage = "Details are required.")]
        public string Details { get; set; } = null!;
    }
}
