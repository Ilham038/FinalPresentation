using BakuElectronicsApp.Helpers.Constants;
using BakuElectronicsApp.Models;
using Microsoft.AspNetCore.Identity;

namespace BakuElectronicsApp.Data
{
    public static class DbInitializer
    {
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<AppUser>>();

            string[] roles = [Role.SuperAdmin, Role.Admin, Role.User];

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new IdentityRole(role));
            }

            string superAdminUserName = "IlhamSA";
            string superAdminEmail = "samedovilham111@gmail.com";
            string superAdminPassword = "Ilham123_";

            var user = await userManager.FindByNameAsync(superAdminUserName);

            if (user is null)
            {
                user = new AppUser
                {
                    FullName = "Ilham Samedov",
                    UserName = superAdminUserName,
                    Email = superAdminEmail,
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(user, superAdminPassword);

                if (result.Succeeded)
                    await userManager.AddToRoleAsync(user, Role.SuperAdmin);
            }
        }
    }
}
