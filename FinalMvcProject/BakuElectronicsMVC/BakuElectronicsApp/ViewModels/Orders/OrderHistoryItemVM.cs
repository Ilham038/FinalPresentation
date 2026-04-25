using BakuElectronicsApp.Helpers.Constants;

namespace BakuElectronicsApp.ViewModels.Orders
{
    public class OrderHistoryItemVM
    {
        public int Id { get; set; }
        public DateTime CreateDate { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal TotalDiscount { get; set; }
        public int ItemCount { get; set; }
        public OrderStatus Status { get; set; }
    }
}
