namespace BakuElectronicsApp.Models
{
    public class Shop : BaseEntity
    {
        public string Name { get; set; } = null!;
        public string Region { get; set; } = null!;
        public string Address { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        public string WorkingHours { get; set; } = null!;
        public string MapUrl { get; set; } = null!;
    }
}
