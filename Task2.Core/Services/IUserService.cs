using Task2.Core.Models;

namespace Task2.Core.Services;

public interface IUserService
{
    Task<IEnumerable<User>> GetUsersAsync();
    Task<User?> GetUserAsync(int id);
    Task<int> SaveUserAsync(User user);
    Task<int> DeleteUserAsync(User user);
    Task Init();
}

