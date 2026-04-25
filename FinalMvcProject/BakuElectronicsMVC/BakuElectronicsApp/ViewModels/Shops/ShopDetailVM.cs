namespace BakuElectronicsApp.ViewModels.Shops
{
    public class ShopDetailVM
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Region { get; set; } = null!;
        public string Address { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        public string WorkingHours { get; set; } = null!;
        public string MapUrl { get; set; } = null!;
        public DateTime CreateDate { get; set; }
    }
}
