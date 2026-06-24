using TASK_MANAGEMENT_SYSTEM.DTOs;
using TASK_MANAGEMENT_SYSTEM.Repositories.Interfaces;
using TASK_MANAGEMENT_SYSTEM.Services.Interfaces;

namespace TASK_MANAGEMENT_SYSTEM.Services.Implementations
{
    public class TaskService : ITaskService
    {
        private readonly ITaskRepository _taskRepository;
        private readonly IUserRepository _userRepository;

        private readonly string[] _validStatuses = { "Todo", "In Progress", "Done" };

        public TaskService(ITaskRepository taskRepository, IUserRepository userRepository)
        {
            _taskRepository = taskRepository;
            _userRepository = userRepository;
        }

        public async Task<ApiResponse<List<TaskItemResponseDto>>> GetAllTasksAsync()
        {
            var tasks = await _taskRepository.GetAllTasksAsync();
            return ApiResponse<List<TaskItemResponseDto>>.SuccessResponse(tasks, "Tasks retrieved successfully.");
        }

        public async Task<ApiResponse<TaskItemResponseDto>> GetTaskByIdAsync(int taskId)
        {
            if (taskId <= 0)
                return ApiResponse<TaskItemResponseDto>.FailResponse("Invalid task ID.");

            var task = await _taskRepository.GetTaskByIdAsync(taskId);
            if (task == null)
                return ApiResponse<TaskItemResponseDto>.FailResponse("Task not found.");

            return ApiResponse<TaskItemResponseDto>.SuccessResponse(task, "Task retrieved successfully.");
        }

        public async Task<ApiResponse<List<TaskItemResponseDto>>> SearchTasksAsync(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                var all = await _taskRepository.GetAllTasksAsync();
                return ApiResponse<List<TaskItemResponseDto>>.SuccessResponse(all, "Tasks retrieved successfully.");
            }

            var tasks = await _taskRepository.SearchTasksAsync(name.Trim());
            return ApiResponse<List<TaskItemResponseDto>>.SuccessResponse(tasks, "Search completed successfully.");
        }

        public async Task<ApiResponse<TaskItemResponseDto>> AddTaskAsync(CreateTaskItemDto dto)
        {
            var errors = ValidateTaskFields(dto.Title, dto.Description, dto.Status, dto.UserId);

            if (errors.Count == 0)
            {
                var user = await _userRepository.GetUserByIdAsync(dto.UserId);
                if (user == null)
                    errors.Add("Selected user does not exist.");
            }

            if (errors.Count > 0)
                return ApiResponse<TaskItemResponseDto>.FailResponse("Validation failed.", errors);

            var newId = await _taskRepository.AddTaskAsync(dto);
            var created = await _taskRepository.GetTaskByIdAsync(newId);

            return ApiResponse<TaskItemResponseDto>.SuccessResponse(created!, "Task created successfully.");
        }

        public async Task<ApiResponse<TaskItemResponseDto>> UpdateTaskAsync(int taskId, UpdateTaskItemDto dto)
        {
            if (taskId <= 0)
                return ApiResponse<TaskItemResponseDto>.FailResponse("Invalid task ID.");

            var taskExists = await _taskRepository.TaskExistsAsync(taskId);
            if (!taskExists)
                return ApiResponse<TaskItemResponseDto>.FailResponse("Task not found.");

            var errors = ValidateTaskFields(dto.Title, dto.Description, dto.Status, dto.UserId);

            if (errors.Count == 0)
            {
                var user = await _userRepository.GetUserByIdAsync(dto.UserId);
                if (user == null)
                    errors.Add("Selected user does not exist.");
            }

            if (errors.Count > 0)
                return ApiResponse<TaskItemResponseDto>.FailResponse("Validation failed.", errors);

            await _taskRepository.UpdateTaskAsync(taskId, dto);
            var updated = await _taskRepository.GetTaskByIdAsync(taskId);

            return ApiResponse<TaskItemResponseDto>.SuccessResponse(updated!, "Task updated successfully.");
        }

        public async Task<ApiResponse<string>> ChangeStatusAsync(int taskId, ChangeStatusDto dto)
        {
            if (taskId <= 0)
                return ApiResponse<string>.FailResponse("Invalid task ID.");

            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(dto.Status))
                errors.Add("Status is required.");
            else if (!_validStatuses.Contains(dto.Status))
                errors.Add("Status must be Todo, In Progress, or Done.");

            if (errors.Count > 0)
                return ApiResponse<string>.FailResponse("Validation failed.", errors);

            var taskExists = await _taskRepository.TaskExistsAsync(taskId);
            if (!taskExists)
                return ApiResponse<string>.FailResponse("Task not found.");

            await _taskRepository.ChangeStatusAsync(taskId, dto.Status);

            return ApiResponse<string>.SuccessResponse("Status updated.", "Task status changed successfully.");
        }

        public async Task<ApiResponse<string>> DeleteTaskAsync(int taskId)
        {
            if (taskId <= 0)
                return ApiResponse<string>.FailResponse("Invalid task ID.");

            var taskExists = await _taskRepository.TaskExistsAsync(taskId);
            if (!taskExists)
                return ApiResponse<string>.FailResponse("Task not found.");

            await _taskRepository.DeleteTaskAsync(taskId);

            return ApiResponse<string>.SuccessResponse("Task deleted.", "Task deleted successfully.");
        }

        private List<string> ValidateTaskFields(string title, string? description, string status, int userId)
        {
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(title))
                errors.Add("Title is required.");
            else if (title.Length > 200)
                errors.Add("Title must not exceed 200 characters.");

            if (description != null && description.Length > 500)
                errors.Add("Description must not exceed 500 characters.");

            if (string.IsNullOrWhiteSpace(status))
                errors.Add("Status is required.");
            else if (!_validStatuses.Contains(status))
                errors.Add("Status must be Todo, In Progress, or Done.");

            if (userId <= 0)
                errors.Add("UserId is required and must be a positive integer.");

            return errors;
        }
    }
}
