using System.Text.RegularExpressions;
using TASK_MANAGEMENT_SYSTEM.DTOs;
using TASK_MANAGEMENT_SYSTEM.Models;
using TASK_MANAGEMENT_SYSTEM.Repositories.Interfaces;
using TASK_MANAGEMENT_SYSTEM.Services.Interfaces;

namespace TASK_MANAGEMENT_SYSTEM.Services.Implementations
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<ApiResponse<List<User>>> GetAllUsersAsync()
        {
            var users = await _userRepository.GetAllUsersAsync();
            return ApiResponse<List<User>>.SuccessResponse(users, "Users retrieved successfully.");
        }

        public async Task<ApiResponse<User>> GetUserByIdAsync(int userId)
        {
            if (userId <= 0)
                return ApiResponse<User>.FailResponse("Invalid user ID.", new List<string> { "UserId must be a positive integer." });

            var user = await _userRepository.GetUserByIdAsync(userId);
            if (user == null)
                return ApiResponse<User>.FailResponse("User not found.");

            return ApiResponse<User>.SuccessResponse(user, "User retrieved successfully.");
        }

        public async Task<ApiResponse<User>> AddUserAsync(CreateUserDto dto)
        {
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(dto.UserName))
                errors.Add("UserName is required.");
            else if (dto.UserName.Length > 100)
                errors.Add("UserName must not exceed 100 characters.");

            if (string.IsNullOrWhiteSpace(dto.Email))
                errors.Add("Email is required.");
            else if (dto.Email.Length > 100)
                errors.Add("Email must not exceed 100 characters.");
            else if (!Regex.IsMatch(dto.Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                errors.Add("Email format is invalid.");
            else
            {
                var existing = await _userRepository.GetUserByEmailAsync(dto.Email);
                if (existing != null)
                    errors.Add("Email already exists.");
            }

            if (errors.Count > 0)
                return ApiResponse<User>.FailResponse("Validation failed.", errors);

            var user = new User
            {
                UserName = dto.UserName.Trim(),
                Email = dto.Email.Trim()
            };

            var newId = await _userRepository.AddUserAsync(user);
            user.UserId = newId;

            return ApiResponse<User>.SuccessResponse(user, "User created successfully.");
        }

        public async Task<ApiResponse<UserWithTasksDto>> GetUserWithTasksAsync(int userId)
        {
            if (userId <= 0)
                return ApiResponse<UserWithTasksDto>.FailResponse("Invalid user ID.");

            var result = await _userRepository.GetUserWithTasksAsync(userId);
            if (result == null)
                return ApiResponse<UserWithTasksDto>.FailResponse("User not found.");

            return ApiResponse<UserWithTasksDto>.SuccessResponse(result, "User with tasks retrieved successfully.");
        }
    }
}

