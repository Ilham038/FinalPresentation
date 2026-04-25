using BakuElectronicsApp.Helpers.Constants;

namespace BakuElectronicsApp.ViewModels.Orders
{
    public class OrderHistoryDetailVM
    {
        public int Id { get; set; }
        public DateTime CreateDate { get; set; }

        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        public string Address { get; set; } = null!;

        public decimal TotalAmount { get; set; }
        public decimal TotalDiscount { get; set; }
        public OrderStatus Status { get; set; }

        public IReadOnlyList<OrderItemDetailVM> Items { get; set; } = [];
    }
}
