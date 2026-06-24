using TASK_MANAGEMENT_SYSTEM.DTOs;

namespace TASK_MANAGEMENT_SYSTEM.Services.Interfaces
{
    public interface ITaskService
    { 
        Task<ApiResponse<List<TaskItemResponseDto>>> GetAllTasksAsync();
        Task<ApiResponse<TaskItemResponseDto>> GetTaskByIdAsync(int taskId);
        Task<ApiResponse<List<TaskItemResponseDto>>> SearchTasksAsync(string name);
        Task<ApiResponse<TaskItemResponseDto>> AddTaskAsync(CreateTaskItemDto dto);
        Task<ApiResponse<TaskItemResponseDto>> UpdateTaskAsync(int taskId, UpdateTaskItemDto dto);
        Task<ApiResponse<string>> ChangeStatusAsync(int taskId, ChangeStatusDto dto);
        Task<ApiResponse<string>> DeleteTaskAsync(int taskId);
    }
}
