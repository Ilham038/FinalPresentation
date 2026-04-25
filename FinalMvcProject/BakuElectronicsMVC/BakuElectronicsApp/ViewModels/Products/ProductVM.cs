namespace BakuElectronicsApp.ViewModels.Products
{
    public class ProductVM
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string MainImage { get; set; } = null!;
        public decimal Price { get; set; }
        public decimal? OldPrice { get; set; }
        public string CategoryName { get; set; } = null!;
        public string SubCategoryName { get; set; } = null!;
        public bool IsPublished { get; set; }
        public bool IsBestSeller { get; set; }
        public bool IsSpecialOffer { get; set; }
        public bool IsPreOrder { get; set; }
        public int StockQuantity { get; set; }
        public DateTime CreateDate { get; set; }
    }
}
