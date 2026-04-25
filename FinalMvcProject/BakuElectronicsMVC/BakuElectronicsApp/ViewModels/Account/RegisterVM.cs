using System.ComponentModel.DataAnnotations;

namespace BakuElectronicsApp.ViewModels.Account
{
    public class RegisterVM
    {
        [Required(ErrorMessage = "Ad və Soyad tələb olunur.")]
        public string FullName { get; set; } = null!;

        [Required(ErrorMessage = "İstifadəçi adı tələb olunur.")]
        public string UserName { get; set; } = null!;

        [Required(ErrorMessage = "E-poçt tələb olunur.")]
        [EmailAddress(ErrorMessage = "E-poçt formatı düzgün deyil.")]
        public string Email { get; set; } = null!;

        [Required(ErrorMessage = "Şifrə tələb olunur.")]
        [DataType(DataType.Password)]
        [MinLength(8, ErrorMessage = "Şifrə minimum 8 simvol olmalıdır.")]
        public string Password { get; set; } = null!;

        [Required(ErrorMessage = "Şifrə təsdiqi tələb olunur.")]
        [DataType(DataType.Password)]
        [Compare(nameof(Password), ErrorMessage = "Şifrələr uyğun gəlmir.")]
        public string ConfirmPassword { get; set; } = null!;
    }
}
