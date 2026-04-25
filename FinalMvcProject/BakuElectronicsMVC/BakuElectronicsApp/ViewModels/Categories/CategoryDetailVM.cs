namespace BakuElectronicsApp.ViewModels.Categories
{
    public class CategoryDetailVM
    {
        public string Name { get; set; } = null!;
        public string Slug { get; set; } = null!;
        public string? Icon { get; set; }
        public DateTime CreateDate { get; set; }
        public IReadOnlyList<string> SubCategories { get; set; } = [];
    }
}
