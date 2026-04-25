namespace BakuElectronicsApp.ViewModels.Products
{
    public class ProductDetailVM
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Slug { get; set; } = null!;
        public string Description { get; set; } = null!;
        public decimal Price { get; set; }
        public decimal? OldPrice { get; set; }
        public decimal DiscountAmount { get; set; }
        public int StockQuantity { get; set; }

        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = null!;
        public string CategorySlug { get; set; } = null!;

        public int SubCategoryId { get; set; }
        public string SubCategoryName { get; set; } = null!;
        public string SubCategorySlug { get; set; } = null!;

        public double Rating { get; set; }
        public int ReviewCount { get; set; }
        public bool IsInWishlist { get; set; }

        public string MainImage { get; set; } = null!;
        public IReadOnlyList<ProductImageItemVM> Images { get; set; } = [];
        public IReadOnlyList<ProductSpecificationItemVM> Specifications { get; set; } = [];
        public IReadOnlyList<ProductReviewItemVM> Reviews { get; set; } = [];
    }
}
