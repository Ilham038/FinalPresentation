namespace BakuElectronicsApp.ViewModels.CorporateSales
{
    public class CorporateSalesUIVM
    {
        public string BannerImage { get; set; } = null!;
        public string Title { get; set; } = null!;
        public string MainHighlightText { get; set; } = null!;
        public string FirstDescription { get; set; } = null!;
        public string? AdvantagesTitle { get; set; }
        public string? FirstAdvantage { get; set; }
        public string? SecondAdvantage { get; set; }
        public string? ThirdAdvantage { get; set; }
        public string? BottomDescription { get; set; }
        public string? ContactTitle { get; set; }
        public string? FooterHighlightText { get; set; }

        public IReadOnlyList<string> Phones { get; set; } = Array.Empty<string>();
        public IReadOnlyList<string> Emails { get; set; } = Array.Empty<string>();
    }
}
