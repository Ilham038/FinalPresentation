namespace BakuElectronicsApp.ViewModels.DeliveryPayments
{
    public class DeliveryPaymentItemDetailVM
    {
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string ImagePath { get; set; } = null!;
        public string TabName { get; set; } = null!;
        public bool IsImageLeft { get; set; }
        public bool ShowReadMore { get; set; }
        public string? LinkText { get; set; }
        public string? LinkUrl { get; set; }
        public DateTime CreateDate { get; set; }
    }
}
