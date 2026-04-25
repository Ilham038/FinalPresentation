using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace BakuElectronicsApp.ViewModels.InfoCards
{
    public class InfoCardCreateVM
    {
        [Required, MaxLength(60)]
        public string Title { get; set; }

        [Required, MaxLength(120)]
        public string Description { get; set; }

        [Required]
        public string Url { get; set; }

        [Required(ErrorMessage = "Icon is required.")]
        public IFormFile IconFile { get; set; }
    }
}
