using System.ComponentModel.DataAnnotations;

namespace BakuElectronicsApp.ViewModels.Account
{
    public class LoginVM
    {
        [Required(ErrorMessage = "E-poçt və ya istifadəçi adı tələb olunur.")]
        public string UserNameOrEmail { get; set; } = null!;

        [Required(ErrorMessage = "Şifrə tələb olunur.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = null!;

        public bool RememberMe { get; set; }
    }
}
