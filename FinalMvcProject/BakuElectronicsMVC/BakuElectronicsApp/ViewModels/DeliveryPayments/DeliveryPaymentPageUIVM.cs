namespace BakuElectronicsApp.ViewModels.DeliveryPayments
{
    public class DeliveryPaymentPageUIVM
    {
        public string Title { get; set; } = null!;
        public IReadOnlyList<DeliveryPaymentItemUIVM> DeliveryItems { get; set; } = [];
        public IReadOnlyList<DeliveryPaymentItemUIVM> PaymentItems { get; set; } = [];
    }
}
