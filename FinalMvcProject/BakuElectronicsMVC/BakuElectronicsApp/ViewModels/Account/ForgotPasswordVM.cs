using System.ComponentModel.DataAnnotations;

namespace BakuElectronicsApp.ViewModels.Account
{
    public class ForgotPasswordVM
    {
        [Required(ErrorMessage = "E-poçt tələb olunur.")]
        [EmailAddress(ErrorMessage = "E-poçt formatı düzgün deyil.")]
        public string Email { get; set; } = null!;
    }
}
