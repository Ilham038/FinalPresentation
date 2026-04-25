namespace BakuElectronicsApp.ViewModels.DeliveryPayments
{
    public class DeliveryPaymentItemVM
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public string TabName { get; set; } = null!;
        public bool IsImageLeft { get; set; }
        public bool ShowReadMore { get; set; }
        public DateTime CreateDate { get; set; }
    }
}
