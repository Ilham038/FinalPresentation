namespace BakuElectronicsApp.ViewModels.Brands
{
    public class BrandEditVM
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string ExistingLogoPath { get; set; } = null!;
        public IFormFile? Logo { get; set; }
    }
}
