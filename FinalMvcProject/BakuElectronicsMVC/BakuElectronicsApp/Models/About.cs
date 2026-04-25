namespace BakuElectronicsApp.Models
{
    public class About : BaseEntity
    {
        public string BannerImage { get; set; } = null!;

        public string Paragraph1 { get; set; } = null!;
        public string Paragraph2 { get; set; } = null!;
        public string Paragraph3 { get; set; } = null!;
    }
}
