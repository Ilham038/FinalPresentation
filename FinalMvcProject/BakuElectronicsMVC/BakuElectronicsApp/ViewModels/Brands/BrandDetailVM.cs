namespace BakuElectronicsApp.ViewModels.Brands
{
    public class BrandDetailVM
    {
        public int Id { get; set; }
        public string LogoPath { get; set; } = null!;
        public string? Name { get; set; }
        public DateTime CreateDate { get; set; }
    }
}
