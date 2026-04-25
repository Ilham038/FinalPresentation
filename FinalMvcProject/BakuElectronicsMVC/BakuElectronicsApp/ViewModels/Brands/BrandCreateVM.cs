using System.ComponentModel.DataAnnotations;

namespace BakuElectronicsApp.ViewModels.Brands
{
    public class BrandCreateVM
    {
        public string? Name { get; set; }

        [Required(ErrorMessage = "Logo is required.")]
        public IFormFile Logo { get; set; } = null!;
    }
}
