using System.ComponentModel.DataAnnotations;

namespace BakuElectronicsApp.ViewModels.Campaigns
{
    public class CampaignCreateVM
    {
        [Required(ErrorMessage = "Title is required.")]
        public string Title { get; set; } = null!;

        public string? RedirectUrl { get; set; }

        [Required(ErrorMessage = "Start date is required.")]
        [DataType(DataType.DateTime)]
        public DateTime StartDate { get; set; }

        [Required(ErrorMessage = "End date is required.")]
        [DataType(DataType.DateTime)]
        public DateTime EndDate { get; set; }

        public bool ShowInSlider { get; set; }

        [Required(ErrorMessage = "Image is required.")]
        public IFormFile Photo { get; set; } = null!;
    }
}
