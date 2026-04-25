namespace BakuElectronicsApp.Models
{
    public class DeliveryPaymentPage : BaseEntity
    {
        public string Title { get; set; } = null!;

        public ICollection<DeliveryPaymentItem> Items { get; set; } = [];
    }
}
