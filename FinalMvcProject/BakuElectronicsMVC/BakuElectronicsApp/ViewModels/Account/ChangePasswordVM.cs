using System.ComponentModel.DataAnnotations;

namespace BakuElectronicsApp.ViewModels.Account
{
    public class ChangePasswordVM
    {
        [Required(ErrorMessage = "Cari şifrə tələb olunur.")]
        [DataType(DataType.Password)]
        public string CurrentPassword { get; set; } = null!;

        [Required(ErrorMessage = "Yeni şifrə tələb olunur.")]
        [DataType(DataType.Password)]
        [MinLength(8, ErrorMessage = "Yeni şifrə minimum 8 simvol olmalıdır.")]
        public string NewPassword { get; set; } = null!;

        [Required(ErrorMessage = "Şifrə təsdiqi tələb olunur.")]
        [DataType(DataType.Password)]
        [Compare(nameof(NewPassword), ErrorMessage = "Şifrələr uyğun gəlmir.")]
        public string ConfirmNewPassword { get; set; } = null!;
    }
}
