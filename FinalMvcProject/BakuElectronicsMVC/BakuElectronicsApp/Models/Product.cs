namespace BakuElectronicsApp.Models
{
    public class Product : BaseEntity
    {
        public string Name { get; set; } = null!;
        public string Slug { get; set; } = null!;
        public string Description { get; set; } = null!;

        public decimal Price { get; set; }
        public decimal? OldPrice { get; set; }

        public bool IsFeatured { get; set; }
        public bool IsBestSeller { get; set; }
        public bool IsSpecialOffer { get; set; }
        public bool IsPreOrder { get; set; }
        public bool IsPublished { get; set; } = true;

        public int StockQuantity { get; set; }

        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;

        public int SubCategoryId { get; set; }
        public SubCategory SubCategory { get; set; } = null!;

        public ICollection<ProductImage> Images { get; set; } = new List<ProductImage>();
        public ICollection<ProductSpecification> Specifications { get; set; } = new List<ProductSpecification>();
        public ICollection<ProductReview> Reviews { get; set; } = new List<ProductReview>();
        public ICollection<BasketItem> BasketItems { get; set; } = new List<BasketItem>();
        public ICollection<WishlistItem> WishlistItems { get; set; } = new List<WishlistItem>();
    }
}
