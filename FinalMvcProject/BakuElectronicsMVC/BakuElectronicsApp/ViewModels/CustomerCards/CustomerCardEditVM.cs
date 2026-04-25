using System.ComponentModel.DataAnnotations;

namespace BakuElectronicsApp.ViewModels.CustomerCards
{
    public class CustomerCardEditVM
    {
        public int Id { get; set; }
        public string ExistingIcon { get; set; } = null!;

        [Required(ErrorMessage = "Page title is required.")]
        public string Title { get; set; } = null!;

        [Required(ErrorMessage = "Terms tab title is required.")]
        public string TermsTabTitle { get; set; } = null!;

        [Required(ErrorMessage = "General tab title is required.")]
        public string GeneralTabTitle { get; set; } = null!;

        public IFormFile? Photo { get; set; }

        [Required(ErrorMessage = "Feature text is required.")]
        public string FeatureText { get; set; } = null!;

        [Required(ErrorMessage = "Terms content title is required.")]
        public string TermsContentTitle { get; set; } = null!;

        [Required(ErrorMessage = "Terms items are required.")]
        public string TermsItems { get; set; } = null!;

        [Required(ErrorMessage = "General content title is required.")]
        public string GeneralContentTitle { get; set; } = null!;

        [Required(ErrorMessage = "General items are required.")]
        public string GeneralItems { get; set; } = null!;
    }
}
