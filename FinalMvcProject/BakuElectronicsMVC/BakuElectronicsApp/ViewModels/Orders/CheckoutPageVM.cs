namespace BakuElectronicsApp.ViewModels.Orders
{
    public class CheckoutPageVM
    {
        public CheckoutCreateVM Form { get; set; } = new();
        public CheckoutSummaryVM Summary { get; set; } = new();
    }
}
