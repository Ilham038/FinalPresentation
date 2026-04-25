using BakuElectronicsApp.Helpers.Constants;

namespace BakuElectronicsApp.Models
{
    public class DeliveryPaymentItem : BaseEntity
    {
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string ImagePath { get; set; } = null!;
        public bool IsImageLeft { get; set; }
        public bool ShowReadMore { get; set; }
        public string? LinkText { get; set; }
        public string? LinkUrl { get; set; }

        public DeliveryPaymentTab Tab { get; set; }

        public int DeliveryPaymentPageId { get; set; }
        public DeliveryPaymentPage DeliveryPaymentPage { get; set; } = null!;
    }
}
