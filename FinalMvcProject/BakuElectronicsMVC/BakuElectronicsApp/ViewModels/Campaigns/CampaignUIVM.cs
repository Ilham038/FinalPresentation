namespace BakuElectronicsApp.ViewModels.Campaigns
{
    public class CampaignUIVM
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public string Image { get; set; } = null!;
        public string? RedirectUrl { get; set; }
        public DateTime EndDate { get; set; }
    }
}
