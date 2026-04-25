namespace BakuElectronicsApp.Models
{
    public class BuyerProtection : BaseEntity
    {
        public string BannerImage { get; set; } = null!;
        public string Title { get; set; } = null!;
        public string ContentHtml { get; set; } = null!;
    }
}
