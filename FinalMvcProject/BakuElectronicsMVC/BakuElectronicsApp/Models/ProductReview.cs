namespace BakuElectronicsApp.Models
{
    public class ProductReview : BaseEntity
    {
        public int Rating { get; set; }
        public string Comment { get; set; } = null!;

        public string AppUserId { get; set; } = null!;
        public AppUser AppUser { get; set; } = null!;

        public int ProductId { get; set; }
        public Product Product { get; set; } = null!;

        public bool IsApproved { get; set; } = true;
    }
}
