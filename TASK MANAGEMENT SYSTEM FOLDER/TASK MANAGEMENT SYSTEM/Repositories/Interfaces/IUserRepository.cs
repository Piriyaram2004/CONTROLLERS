using TASK_MANAGEMENT_SYSTEM.DTOs;
using TASK_MANAGEMENT_SYSTEM.Models;

namespace TASK_MANAGEMENT_SYSTEM.Repositories.Interfaces
{
    public interface IUserRepository
    {
        Task<List<User>> GetAllUsersAsync();
        Task<User?> GetUserByIdAsync(int userId);
        Task<User?> GetUserByEmailAsync(string email);
        Task<int> AddUserAsync(User user);
        Task<UserWithTasksDto?> GetUserWithTasksAsync(int userId);
    }
}
