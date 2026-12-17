using Models;

namespace BalanceScale.services
{
    public interface IDatabaseService
    {
        Task InitializeAsync();
        Task<User> GetUserAsync(string username);
        Task<bool> RegisterUserAsync(User user);
        Task<User> ValidateUserAsync(string username, string password);
        Task<bool> DoesUserExistAsync(string username);
        Task<bool> UpdateUserAsync(User user);
        Task<List<User>> GetAllUsersAsync();
        Task<bool> UpdateUserRoleAsync(int userId, string role);
        Task<bool> DeleteUserAsync(int userId);
    }
}
