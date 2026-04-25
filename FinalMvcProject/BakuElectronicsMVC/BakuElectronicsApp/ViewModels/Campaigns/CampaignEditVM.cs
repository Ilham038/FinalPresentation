using System.ComponentModel.DataAnnotations;

namespace BakuElectronicsApp.ViewModels.Campaigns
{
    public class CampaignEditVM
    {
        public int Id { get; set; }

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

        public string ExistingImage { get; set; } = null!;

        public IFormFile? Photo { get; set; }
    }
}
