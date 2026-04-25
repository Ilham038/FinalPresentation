namespace BakuElectronicsApp.ViewModels.Campaigns
{
    public class CampaignDetailVM
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public string Image { get; set; } = null!;
        public string? RedirectUrl { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool ShowInSlider { get; set; }
        public bool IsExpired { get; set; }
        public DateTime CreateDate { get; set; }
    }
}
