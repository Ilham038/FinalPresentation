using BakuElectronicsApp.Helpers.Constants;

namespace BakuElectronicsApp.ViewModels.Orders
{
    public class OrderVM
    {
        public int Id { get; set; }
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        public decimal TotalAmount { get; set; }
        public decimal TotalDiscount { get; set; }
        public OrderStatus Status { get; set; }
        public int ItemCount { get; set; }
        public DateTime CreateDate { get; set; }
    }
}
