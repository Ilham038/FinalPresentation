namespace BakuElectronicsApp.ViewModels.Categories
{
    public class CategoryVM
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Slug { get; set; } = null!;
        public string? Icon { get; set; }
        public DateTime CreateDate { get; set; }
        public int SubCategoryCount { get; set; }
    }
}
