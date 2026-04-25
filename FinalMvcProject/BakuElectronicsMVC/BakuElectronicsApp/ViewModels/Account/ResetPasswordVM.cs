using System.ComponentModel.DataAnnotations;

namespace BakuElectronicsApp.ViewModels.Account
{
    public class ResetPasswordVM
    {
        public string UserId { get; set; } = null!;
        public string Token { get; set; } = null!;

        [Required(ErrorMessage = "Yeni şifrə tələb olunur.")]
        [DataType(DataType.Password)]
        [MinLength(8, ErrorMessage = "Şifrə minimum 8 simvol olmalıdır.")]
        public string Password { get; set; } = null!;

        [Required(ErrorMessage = "Şifrə təsdiqi tələb olunur.")]
        [DataType(DataType.Password)]
        [Compare(nameof(Password), ErrorMessage = "Şifrələr uyğun gəlmir.")]
        public string ConfirmPassword { get; set; } = null!;
    }
}
