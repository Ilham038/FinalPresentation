namespace BakuElectronicsApp.ViewModels.Basket
{
    public class BasketItemVM
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = null!;
        public string ProductSlug { get; set; } = null!;
        public string Image { get; set; } = null!;
        public decimal Price { get; set; }
        public decimal? OldPrice { get; set; }
        public int Count { get; set; }
        public decimal TotalPrice => Price * Count;
    }
}
