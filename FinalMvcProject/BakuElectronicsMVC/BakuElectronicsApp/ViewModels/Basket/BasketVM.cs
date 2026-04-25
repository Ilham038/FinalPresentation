namespace BakuElectronicsApp.ViewModels.Basket
{
    public class BasketVM
    {
        public IReadOnlyList<BasketItemVM> Items { get; set; } = [];
        public decimal TotalAmount { get; set; }
        public decimal TotalDiscount { get; set; }
        public bool IsEmpty => !Items.Any();
    }
}
