namespace BakuElectronicsApp.Models
{
    public class Campaign : BaseEntity
    {
        public string Title { get; set; } = null!;
        public string Image { get; set; } = null!;
        public string? RedirectUrl { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool ShowInSlider { get; set; }
    }
}
