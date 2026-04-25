using Microsoft.AspNetCore.Identity;

namespace BakuElectronicsApp.Models
{
    public class AppUser : IdentityUser
    {
        public string FullName { get; set; } = null!;
    }
}
