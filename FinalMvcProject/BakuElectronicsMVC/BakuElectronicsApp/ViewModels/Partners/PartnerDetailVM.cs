namespace BakuElectronicsApp.ViewModels.Partners
{
    public class PartnerDetailVM
    {
        public int Id { get; set; }
        public string Logo { get; set; } = null!;
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string Details { get; set; } = null!;
        public DateTime CreateDate { get; set; }
    }
}
