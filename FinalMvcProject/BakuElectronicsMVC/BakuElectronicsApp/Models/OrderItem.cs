namespace BakuElectronicsApp.Models
{
    public class OrderItem : BaseEntity
    {
        public int OrderId { get; set; }
        public Order Order { get; set; } = null!;

        public int ProductId { get; set; }
        public Product Product { get; set; } = null!;

        public string ProductName { get; set; } = null!;
        public string ProductImage { get; set; } = null!;

        public decimal Price { get; set; }
        public decimal? OldPrice { get; set; }
        public int Count { get; set; }
        public decimal TotalPrice { get; set; }
    }
}
