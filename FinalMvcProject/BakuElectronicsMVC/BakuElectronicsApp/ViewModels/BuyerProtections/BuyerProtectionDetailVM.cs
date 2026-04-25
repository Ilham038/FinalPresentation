namespace BakuElectronicsApp.ViewModels.BuyerProtections
{
    public class BuyerProtectionDetailVM
    {
        public int Id { get; set; }
        public string BannerImage { get; set; } = null!;
        public string Title { get; set; } = null!;
        public string ContentHtml { get; set; } = null!;
        public DateTime CreateDate { get; set; }
    }
}
