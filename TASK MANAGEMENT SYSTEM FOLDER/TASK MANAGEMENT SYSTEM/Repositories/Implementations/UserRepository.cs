using Microsoft.Data.SqlClient;
using TASK_MANAGEMENT_SYSTEM.DTOs;
using TASK_MANAGEMENT_SYSTEM.Models;
using TASK_MANAGEMENT_SYSTEM.Repositories.Interfaces;

namespace TASK_MANAGEMENT_SYSTEM.Repositories.Implementations
{
    public class UserRepository : IUserRepository
    {
        private readonly string _connectionString;

        public UserRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")!;
        }

        public async Task<List<User>> GetAllUsersAsync()
        {
            var users = new List<User>();
            var sql = "SELECT UserId, UserName, Email FROM Users";

            using SqlConnection connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();
            using var cmd = new SqlCommand(sql, connection);
            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                users.Add(new User
                {
                    UserId = reader.GetInt32(0),
                    UserName = reader.GetString(1),
                    Email = reader.GetString(2)
                });
            }

            return users;
        }

        public async Task<User?> GetUserByIdAsync(int userId)
        {
            var sql = "SELECT UserId, UserName, Email FROM Users WHERE UserId = @UserId";

            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();
            using var cmd = new SqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@UserId", userId);
            using var reader = await cmd.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return new User
                {
                    UserId = reader.GetInt32(0),
                    UserName = reader.GetString(1),
                    Email = reader.GetString(2)
                };
            }

            return null;
        }

        public async Task<User?> GetUserByEmailAsync(string email)
        {
            var sql = "SELECT UserId, UserName, Email FROM Users WHERE Email = @Email";

            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();
            using var cmd = new SqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@Email", email);
            using var reader = await cmd.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return new User
                {
                    UserId = reader.GetInt32(0),
                    UserName = reader.GetString(1),
                    Email = reader.GetString(2)
                };
            }

            return null;
        }

        public async Task<int> AddUserAsync(User user)
        {
            var sql = @"INSERT INTO Users (UserName, Email) 
                        VALUES (@UserName, @Email);
                        SELECT SCOPE_IDENTITY();";

            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();
            using var cmd = new SqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@UserName", user.UserName);
            cmd.Parameters.AddWithValue("@Email", user.Email);

            var result = await cmd.ExecuteScalarAsync();
            return Convert.ToInt32(result);
        }

        public async Task<UserWithTasksDto?> GetUserWithTasksAsync(int userId)
        {
            var sql = @"
                SELECT 
                    u.UserId, u.UserName, u.Email,
                    t.TaskId, t.Title, t.Description, t.Status, t.CreatedDate, t.UserId AS TaskUserId
                FROM Users u
                LEFT JOIN Tasks t ON u.UserId = t.UserId
                WHERE u.UserId = @UserId";

            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();
            using var cmd = new SqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@UserId", userId);
            using var reader = await cmd.ExecuteReaderAsync();

            UserWithTasksDto? userDto = null;

            while (await reader.ReadAsync())
            {
                if (userDto == null)
                {
                    userDto = new UserWithTasksDto
                    {
                        UserId = reader.GetInt32(0),
                        UserName = reader.GetString(1),
                        Email = reader.GetString(2),
                        Tasks = new List<TaskItemResponseDto>()
                    };
                }

                if (!reader.IsDBNull(3))
                {
                    userDto.Tasks.Add(new TaskItemResponseDto
                    {
                        TaskId = reader.GetInt32(3),
                        Title = reader.GetString(4),
                        Description = reader.IsDBNull(5) ? null : reader.GetString(5),
                        Status = reader.GetString(6),
                        CreatedDate = reader.GetDateTime(7),
                        UserId = reader.GetInt32(8),
                        UserName = userDto.UserName
                    });
                }
            }

            return userDto;
        }
    }
}
