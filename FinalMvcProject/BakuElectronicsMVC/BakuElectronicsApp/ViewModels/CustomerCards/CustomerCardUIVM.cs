namespace BakuElectronicsApp.ViewModels.CustomerCards
{
    public class CustomerCardUIVM
    {
        public string Title { get; set; } = null!;
        public string TermsTabTitle { get; set; } = null!;
        public string GeneralTabTitle { get; set; } = null!;
        public string FeatureIcon { get; set; } = null!;
        public string FeatureText { get; set; } = null!;
        public string TermsContentTitle { get; set; } = null!;
        public IReadOnlyList<string> TermsItems { get; set; } = Array.Empty<string>();
        public string GeneralContentTitle { get; set; } = null!;
        public IReadOnlyList<string> GeneralItems { get; set; } = Array.Empty<string>();
    }
}
