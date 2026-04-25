namespace BakuElectronicsApp.ViewModels.Orders
{
    public class CheckoutSummaryVM
    {
        public IReadOnlyList<CheckoutItemVM> Items { get; set; } = [];
        public decimal TotalAmount { get; set; }
        public decimal TotalDiscount { get; set; }
        public bool IsEmpty => !Items.Any();
    }
}
