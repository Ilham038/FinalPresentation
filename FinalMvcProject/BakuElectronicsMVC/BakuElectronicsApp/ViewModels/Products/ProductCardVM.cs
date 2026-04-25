namespace BakuElectronicsApp.ViewModels.Products
{
    public class ProductCardVM
    {
        public int Id { get; set; }
        public int CategoryId { get; set; }
        public string Name { get; set; } = null!;
        public string Slug { get; set; } = null!;
        public string MainImage { get; set; } = null!;
        public decimal Price { get; set; }
        public decimal? OldPrice { get; set; }
        public decimal DiscountAmount { get; set; }
        public double Rating { get; set; }
        public int ReviewCount { get; set; }
        public bool IsInWishlist { get; set; }
        public int StockQuantity { get; set; }
    }
}
