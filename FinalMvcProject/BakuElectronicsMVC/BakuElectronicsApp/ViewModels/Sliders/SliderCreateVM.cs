using System.ComponentModel.DataAnnotations;

namespace BakuElectronicsApp.ViewModels.Sliders
{
    public class SliderCreateVM
    {
        [Required(ErrorMessage = "Image is required.")]
        public List<IFormFile> Photos { get; set; } = null!;
    }
}
