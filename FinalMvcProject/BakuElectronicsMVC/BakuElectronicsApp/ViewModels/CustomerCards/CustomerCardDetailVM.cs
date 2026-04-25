namespace BakuElectronicsApp.ViewModels.CustomerCards
{
    public class CustomerCardDetailVM
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public string TermsTabTitle { get; set; } = null!;
        public string GeneralTabTitle { get; set; } = null!;
        public string FeatureIcon { get; set; } = null!;
        public string FeatureText { get; set; } = null!;
        public string TermsContentTitle { get; set; } = null!;
        public string TermsItems { get; set; } = null!;
        public string GeneralContentTitle { get; set; } = null!;
        public string GeneralItems { get; set; } = null!;
        public DateTime CreateDate { get; set; }
    }
}
