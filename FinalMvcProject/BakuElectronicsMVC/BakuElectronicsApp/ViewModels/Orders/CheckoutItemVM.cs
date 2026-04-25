namespace BakuElectronicsApp.ViewModels.Orders
{
    public class CheckoutItemVM
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = null!;
        public string ProductImage { get; set; } = null!;
        public decimal Price { get; set; }
        public decimal? OldPrice { get; set; }
        public int Count { get; set; }
        public decimal TotalPrice { get; set; }
    }
}
