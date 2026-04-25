namespace BakuElectronicsApp.ViewModels.SubCategories
{
    public class SubCategoryVM
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Slug { get; set; } = null!;
        public string CategoryName { get; set; } = null!;
        public int ProductCount { get; set; }
        public DateTime CreateDate { get; set; }
    }
}
