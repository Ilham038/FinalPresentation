namespace BakuElectronicsApp.ViewModels.Users
{
    public class UserVM
    {
        public string Id { get; set; } = null!;
        public string FullName { get; set; } = null!;
        public string UserName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public bool EmailConfirmed { get; set; }
        public string Role { get; set; } = null!;
        public bool IsSuperAdmin { get; set; }
        public bool IsAdmin { get; set; }
    }
}
