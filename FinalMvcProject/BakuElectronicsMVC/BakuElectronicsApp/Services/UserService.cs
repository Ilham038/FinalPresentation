using BakuElectronicsApp.Helpers.Constants;
using BakuElectronicsApp.Models;
using BakuElectronicsApp.Services.Interfaces;
using BakuElectronicsApp.ViewModels.Users;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BakuElectronicsApp.Services
{
    public class UserService : IUserService
    {
        private readonly UserManager<AppUser> _userManager;

        public UserService(UserManager<AppUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task<IReadOnlyList<UserVM>> GetAllAsync()
        {
            var users = await _userManager.Users
                .AsNoTracking()
                .OrderBy(x => x.FullName)
                .ToListAsync();

            List<UserVM> data = new();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                string role = roles.FirstOrDefault() ?? Role.User;

                data.Add(new UserVM
                {
                    Id = user.Id,
                    FullName = user.FullName,
                    UserName = user.UserName ?? string.Empty,
                    Email = user.Email ?? string.Empty,
                    EmailConfirmed = user.EmailConfirmed,
                    Role = role,
                    IsSuperAdmin = role == Role.SuperAdmin,
                    IsAdmin = role == Role.Admin
                });
            }

            return data;
        }

        public async Task ChangeRoleAsync(string id)
        {
            var user = await _userManager.FindByIdAsync(id);

            if (user is null)
                throw new KeyNotFoundException("User tapılmadı.");

            var roles = await _userManager.GetRolesAsync(user);
            string currentRole = roles.FirstOrDefault() ?? Role.User;

            if (currentRole == Role.SuperAdmin)
                throw new InvalidOperationException("SuperAdmin rolu dəyişdirilə bilməz.");

            await _userManager.RemoveFromRolesAsync(user, roles);

            string newRole = currentRole == Role.Admin
                ? Role.User
                : Role.Admin;

            var result = await _userManager.AddToRoleAsync(user, newRole);

            if (!result.Succeeded)
                throw new InvalidOperationException("Rol dəyişdirilə bilmədi.");
        }

        public async Task DeleteAsync(string id)
        {
            var user = await _userManager.FindByIdAsync(id);

            if (user is null)
                throw new KeyNotFoundException("User tapılmadı.");

            var roles = await _userManager.GetRolesAsync(user);

            if (roles.Contains(Role.SuperAdmin))
                throw new InvalidOperationException("SuperAdmin silinə bilməz.");

            var result = await _userManager.DeleteAsync(user);

            if (!result.Succeeded)
                throw new InvalidOperationException("User silinə bilmədi.");
        }
    }
}
