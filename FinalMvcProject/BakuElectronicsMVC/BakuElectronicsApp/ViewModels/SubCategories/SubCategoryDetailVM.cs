namespace BakuElectronicsApp.ViewModels.SubCategories
{
    public class SubCategoryDetailVM
    {
        public string Name { get; set; } = null!;
        public string Slug { get; set; } = null!;
        public string CategoryName { get; set; } = null!;
        public DateTime CreateDate { get; set; }
    }
}
