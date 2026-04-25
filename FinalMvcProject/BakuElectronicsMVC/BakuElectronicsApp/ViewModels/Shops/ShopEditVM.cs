using System.ComponentModel.DataAnnotations;

namespace BakuElectronicsApp.ViewModels.Shops
{
    public class ShopEditVM
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required.")]
        public string Name { get; set; } = null!;

        [Required(ErrorMessage = "Region is required.")]
        public string Region { get; set; } = null!;

        [Required(ErrorMessage = "Address is required.")]
        public string Address { get; set; } = null!;

        [Required(ErrorMessage = "Phone number is required.")]
        [RegularExpression(@"^\+?[0-9\s\-\(\)]+$", ErrorMessage = "Phone number format is invalid.")]
        public string PhoneNumber { get; set; } = null!;

        [Required(ErrorMessage = "Working hours are required.")]
        public string WorkingHours { get; set; } = null!;

        [Required(ErrorMessage = "Map url is required.")]
        [Url(ErrorMessage = "Map url format is invalid.")]
        public string MapUrl { get; set; } = null!;
    }
}
