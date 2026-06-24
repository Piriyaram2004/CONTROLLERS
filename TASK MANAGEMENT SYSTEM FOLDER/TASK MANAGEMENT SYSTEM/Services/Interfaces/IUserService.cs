using TASK_MANAGEMENT_SYSTEM.DTOs;
using TASK_MANAGEMENT_SYSTEM.Models;

namespace TASK_MANAGEMENT_SYSTEM.Services.Interfaces
{
    public interface IUserService
    {
        Task<ApiResponse<List<User>>> GetAllUsersAsync();
        Task<ApiResponse<User>> GetUserByIdAsync(int userId);
        Task<ApiResponse<User>> AddUserAsync(CreateUserDto dto);
        Task<ApiResponse<UserWithTasksDto>> GetUserWithTasksAsync(int userId);
    }
}
