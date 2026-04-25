using BakuElectronicsApp.ViewModels.Users;

namespace BakuElectronicsApp.Services.Interfaces
{
    public interface IUserService
    {
        Task<IReadOnlyList<UserVM>> GetAllAsync();
        Task ChangeRoleAsync(string id);
        Task DeleteAsync(string id);
    }
}
