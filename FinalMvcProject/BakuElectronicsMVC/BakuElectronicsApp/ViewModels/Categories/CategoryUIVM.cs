namespace BakuElectronicsApp.ViewModels.Categories
{
    public class CategoryUIVM
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Slug { get; set; } = null!;
        public string? Icon { get; set; }
        public IReadOnlyList<SubCategoryLinkVM> SubCategories { get; set; } = [];
    }
}
