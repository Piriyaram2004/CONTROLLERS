namespace TASK_MANAGEMENT_SYSTEM.Repositories.Interfaces;
 using System.Collections.Generic;
using TASK_MANAGEMENT_SYSTEM.DTOs;

    public interface ITaskRepository
{
    Task<List<TaskItemResponseDto>> GetAllTasksAsync();
    Task<TaskItemResponseDto?> GetTaskByIdAsync(int taskId);
    Task<List<TaskItemResponseDto>> SearchTasksAsync(string name);
    Task<int> AddTaskAsync(DTOs.CreateTaskItemDto dto);
    Task<bool> UpdateTaskAsync(int taskId, DTOs.UpdateTaskItemDto dto);
    Task<bool> ChangeStatusAsync(int taskId, string status);
    Task<bool> DeleteTaskAsync(int taskId);
    Task<bool> TaskExistsAsync(int taskId);

}

