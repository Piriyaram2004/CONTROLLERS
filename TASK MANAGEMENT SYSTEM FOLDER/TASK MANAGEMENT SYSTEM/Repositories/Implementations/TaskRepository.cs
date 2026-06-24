using Microsoft.Data.SqlClient;
using TASK_MANAGEMENT_SYSTEM.DTOs;
using TASK_MANAGEMENT_SYSTEM.Repositories.Interfaces;

namespace TASK_MANAGEMENT_SYSTEM.Repositories.Implementations
{
    public class TaskRepository : ITaskRepository
    {
        private readonly string _connectionString;

        public TaskRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")!;
        }

        private TaskItemResponseDto MapTask(SqlDataReader reader)
        {
            return new TaskItemResponseDto
            {
                TaskId = reader.GetInt32(0),
                Title = reader.GetString(1),
                Description = reader.IsDBNull(2) ? null : reader.GetString(2),
                Status = reader.GetString(3),
                CreatedDate = reader.GetDateTime(4),
                UserId = reader.GetInt32(5),
                UserName = reader.GetString(6)
            };
        }

        private string BaseSelectSql =>
            @"SELECT t.TaskId, t.Title, t.Description, t.Status, t.CreatedDate,
                     t.UserId, u.UserName
              FROM Tasks t
              INNER JOIN Users u ON t.UserId = u.UserId";

        public async Task<List<TaskItemResponseDto>> GetAllTasksAsync()
        {
            var tasks = new List<TaskItemResponseDto>();
            var sql = BaseSelectSql + " ORDER BY t.TaskId DESC";

            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();
            using var cmd = new SqlCommand(sql, connection);
            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
                tasks.Add(MapTask(reader));

            return tasks;
        }

        public async Task<TaskItemResponseDto?> GetTaskByIdAsync(int taskId)
        {
            var sql = BaseSelectSql + " WHERE t.TaskId = @TaskId";

            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();
            using var cmd = new SqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@TaskId", taskId);
            using var reader = await cmd.ExecuteReaderAsync();

            if (await reader.ReadAsync())
                return MapTask(reader);

            return null;
        }

        public async Task<List<TaskItemResponseDto>> SearchTasksAsync(string name)
        {
            var tasks = new List<TaskItemResponseDto>();
            var sql = BaseSelectSql + " WHERE t.Title LIKE @Name ORDER BY t.TaskId DESC";

            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();
            using var cmd = new SqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@Name", "%" + name + "%");
            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
                tasks.Add(MapTask(reader));

            return tasks;
        }

        public async Task<int> AddTaskAsync(CreateTaskItemDto dto)
        {
            var sql = @"INSERT INTO Tasks (Title, Description, Status, UserId)
                        VALUES (@Title, @Description, @Status, @UserId);
                        SELECT SCOPE_IDENTITY();";

            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();
            using var cmd = new SqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@Title", dto.Title);
            cmd.Parameters.AddWithValue("@Description", (object?)dto.Description ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Status", dto.Status);
            cmd.Parameters.AddWithValue("@UserId", dto.UserId);

            var result = await cmd.ExecuteScalarAsync();
            return Convert.ToInt32(result);
        }

        public async Task<bool> UpdateTaskAsync(int taskId, UpdateTaskItemDto dto)
        {
            var sql = @"UPDATE Tasks 
                        SET Title = @Title, Description = @Description,
                            Status = @Status, UserId = @UserId
                        WHERE TaskId = @TaskId";

            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();
            using var cmd = new SqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@Title", dto.Title);
            cmd.Parameters.AddWithValue("@Description", (object?)dto.Description ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Status", dto.Status);
            cmd.Parameters.AddWithValue("@UserId", dto.UserId);
            cmd.Parameters.AddWithValue("@TaskId", taskId);

            var rows = await cmd.ExecuteNonQueryAsync();
            return rows > 0;
        }

        public async Task<bool> ChangeStatusAsync(int taskId, string status)
        {
            var sql = "UPDATE Tasks SET Status = @Status WHERE TaskId = @TaskId";

            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();
            using var cmd = new SqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@Status", status);
            cmd.Parameters.AddWithValue("@TaskId", taskId);

            var rows = await cmd.ExecuteNonQueryAsync();
            return rows > 0;
        }

        public async Task<bool> DeleteTaskAsync(int taskId)
        {
            var sql = "DELETE FROM Tasks WHERE TaskId = @TaskId";

            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();
            using var cmd = new SqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@TaskId", taskId);

            var rows = await cmd.ExecuteNonQueryAsync();
            return rows > 0;
        }

        public async Task<bool> TaskExistsAsync(int taskId)
        {
            var sql = "SELECT COUNT(1) FROM Tasks WHERE TaskId = @TaskId";

            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();
            using var cmd = new SqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@TaskId", taskId);

            var result = await cmd.ExecuteScalarAsync();
            return Convert.ToInt32(result) > 0;
        }
    }
}

