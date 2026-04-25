namespace BakuElectronicsApp.ViewModels.Shops
{
    public class ShopVM
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Region { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        public string WorkingHours { get; set; } = null!;
    }
}
