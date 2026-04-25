using System.ComponentModel.DataAnnotations;

namespace BakuElectronicsApp.ViewModels.Subscribers
{
    public class SubscribeCreateVM
    {
        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Email format is invalid.")]
        [MaxLength(256)]
        public string Email { get; set; } = null!;
    }
}
