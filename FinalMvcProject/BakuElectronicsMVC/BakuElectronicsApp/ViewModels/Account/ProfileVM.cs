namespace BakuElectronicsApp.ViewModels.Account
{
    public class ProfileVM
    {
        public string FullName { get; set; } = null!;
        public string UserName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public bool EmailConfirmed { get; set; }
    }
}
