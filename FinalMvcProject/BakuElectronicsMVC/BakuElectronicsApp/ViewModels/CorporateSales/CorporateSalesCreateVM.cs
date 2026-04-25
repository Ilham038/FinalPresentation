using System.ComponentModel.DataAnnotations;

namespace BakuElectronicsApp.ViewModels.CorporateSales
{
    public class CorporateSalesCreateVM
    {
        [Required(ErrorMessage = "Banner image is required.")]
        public IFormFile Photo { get; set; } = null!;

        [Required(ErrorMessage = "Title is required.")]
        public string Title { get; set; } = null!;

        [Required(ErrorMessage = "Main highlight text is required.")]
        public string MainHighlightText { get; set; } = null!;

        [Required(ErrorMessage = "First description is required.")]
        public string FirstDescription { get; set; } = null!;

        public string? AdvantagesTitle { get; set; }
        public string? FirstAdvantage { get; set; }
        public string? SecondAdvantage { get; set; }
        public string? ThirdAdvantage { get; set; }
        public string? BottomDescription { get; set; }
        public string? ContactTitle { get; set; }
        public string? FooterHighlightText { get; set; }
    }
}
