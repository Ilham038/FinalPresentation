using System.ComponentModel.DataAnnotations;

namespace BakuElectronicsApp.ViewModels.CorporateSales
{
    public class CorporateSalesPhoneEditVM
    {
        public int Id { get; set; }
        public int CorporateSalesId { get; set; }

        [Required(ErrorMessage = "Phone number is required.")]
        [RegularExpression(@"^\+?[0-9\s\-\(\)]+$", ErrorMessage = "Phone number format is invalid.")]
        public string PhoneNumber { get; set; } = null!;
    }
}
