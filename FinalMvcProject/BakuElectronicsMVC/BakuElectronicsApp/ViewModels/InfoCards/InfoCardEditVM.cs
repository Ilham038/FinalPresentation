using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace BakuElectronicsApp.ViewModels.InfoCards
{
    public class InfoCardEditVM
    {
        public int Id { get; set; }

        [Required, MaxLength(60)]
        public string Title { get; set; } = null!;

        [Required, MaxLength(120)]
        public string Description { get; set; } = null!;

        [Required]
        public string Url { get; set; } = null!;
        public string ExistingIconPath { get; set; } = null!;
        public IFormFile? IconFile { get; set; }
    }
}
