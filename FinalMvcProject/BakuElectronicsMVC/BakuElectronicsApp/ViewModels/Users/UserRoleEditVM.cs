using System.ComponentModel.DataAnnotations;

namespace BakuElectronicsApp.ViewModels.Users
{
    public class UserRoleEditVM
    {
        public string Id { get; set; } = null!;

        public string FullName { get; set; } = null!;
        public string UserName { get; set; } = null!;
        public string Email { get; set; } = null!;

        [Required]
        public string Role { get; set; } = null!;

        public IReadOnlyList<string> AvailableRoles { get; set; } = Array.Empty<string>();
    }
}
