using System.ComponentModel.DataAnnotations;

namespace BakuElectronicsApp.ViewModels.CorporateSales
{
    public class CorporateSalesEmailCreateVM
    {
        public int CorporateSalesId { get; set; }

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        public string Email { get; set; } = null!;
    }
}
