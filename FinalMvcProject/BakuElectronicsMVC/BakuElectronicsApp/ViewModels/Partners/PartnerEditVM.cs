using System.ComponentModel.DataAnnotations;

namespace BakuElectronicsApp.ViewModels.Partners
{
    public class PartnerEditVM
    {
        public int Id { get; set; }
        public string ExistingImage { get; set; } = null!;

        public IFormFile? Photo { get; set; }

        [Required(ErrorMessage = "Title is required.")]
        public string Title { get; set; } = null!;

        [Required(ErrorMessage = "Description is required.")]
        public string Description { get; set; } = null!;

        [Required(ErrorMessage = "Details are required.")]
        public string Details { get; set; } = null!;
    }
}
