namespace BakuElectronicsApp.ViewModels.CorporateSales
{
    public class CorporateSalesVM
    {
        public int Id { get; set; }
        public string BannerImage { get; set; } = null!;
        public string Title { get; set; } = null!;
        public string MainHighlightText { get; set; } = null!;
        public int PhoneCount { get; set; }
        public int EmailCount { get; set; }
    }
}
