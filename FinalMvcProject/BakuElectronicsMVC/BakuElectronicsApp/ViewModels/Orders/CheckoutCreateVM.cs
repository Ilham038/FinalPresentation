using System.ComponentModel.DataAnnotations;

namespace BakuElectronicsApp.ViewModels.Orders
{
    public class CheckoutCreateVM
    {
        [Required(ErrorMessage = "Full name is required.")]
        [MaxLength(100)]
        public string FullName { get; set; } = null!;

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress]
        [MaxLength(150)]
        public string Email { get; set; } = null!;

        [Required(ErrorMessage = "Phone number is required.")]
        [MaxLength(30)]
        public string PhoneNumber { get; set; } = null!;

        [Required(ErrorMessage = "Address is required.")]
        [MaxLength(500)]
        public string Address { get; set; } = null!;
    }
}
