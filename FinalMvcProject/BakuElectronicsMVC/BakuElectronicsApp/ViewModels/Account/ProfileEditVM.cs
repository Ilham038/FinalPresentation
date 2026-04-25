using System.ComponentModel.DataAnnotations;

namespace BakuElectronicsApp.ViewModels.Account
{
    public class ProfileEditVM
    {
        [Required(ErrorMessage = "Ad və Soyad tələb olunur.")]
        public string FullName { get; set; } = null!;

        [Required(ErrorMessage = "İstifadəçi adı tələb olunur.")]
        public string UserName { get; set; } = null!;
    }
}
