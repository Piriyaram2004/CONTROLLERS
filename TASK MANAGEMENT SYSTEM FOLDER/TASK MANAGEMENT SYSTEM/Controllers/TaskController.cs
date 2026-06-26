using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TASK_MANAGEMENT_SYSTEM.DTOs;
using TASK_MANAGEMENT_SYSTEM.Services.Interfaces;

namespace TASK_MANAGEMENT_SYSTEM.Controllers
{
    [Route("api/[controller]s")]
    [ApiController]
    public class TaskController : ControllerBase
    {
        private readonly ITaskService _taskService;

        public TaskController(ITaskService taskService)
        {
            _taskService = taskService;
        }

        // GET /api/tasks
        [HttpGet]
        public async Task<IActionResult> GetAllTasks()
        {
            try
            {
                var result = await _taskService.GetAllTasksAsync();
                return Ok(result);
            }
            catch (Exception)
            {
                return StatusCode(500, ApiResponse<object>.FailResponse("An unexpected error occurred."));
            }
        }

        // GET /api/tasks/search?name=value
        [HttpGet("search")]
        public async Task<IActionResult> SearchTasks([FromQuery] string name = "")
        {
            try
            {
                var result = await _taskService.SearchTasksAsync(name);
                return Ok(result);
            }
            catch (Exception)
            {
                return StatusCode(500, ApiResponse<object>.FailResponse("An unexpected error occurred."));
            }
        }

        // GET /api/tasks/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetTaskById(int id)
        {
            try
            {
                var result = await _taskService.GetTaskByIdAsync(id);
                if (!result.Success)
                    return NotFound(result);
                return Ok(result);
            }
            catch (Exception)
            {
                return StatusCode(500, ApiResponse<object>.FailResponse("An unexpected error occurred."));
            }
        }

        // POST /api/tasks
        [HttpPost]
        public async Task<IActionResult> AddTask([FromBody] CreateTaskItemDto dto)
        {
            try
            {
                var result = await _taskService.AddTaskAsync(dto);
                if (!result.Success)
                    return BadRequest(result);
                return CreatedAtAction(nameof(GetTaskById), new { id = result.Data!.TaskId }, result);
            }
            catch (Exception)
            {
                return StatusCode(500, ApiResponse<object>.FailResponse("An unexpected error occurred."));
            }
        }

        // PUT /api/tasks/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTask(int id, [FromBody] UpdateTaskItemDto dto)
        {
            try
            {
                var result = await _taskService.UpdateTaskAsync(id, dto);
                if (!result.Success)
                {
                    if (result.Message == "Task not found.")
                        return NotFound(result);
                    return BadRequest(result);
                }
                return Ok(result);
            }
            catch (Exception)
            {
                return StatusCode(500, ApiResponse<object>.FailResponse("An unexpected error occurred."));
            }
        }

        // PUT /api/tasks/{id}/status
        [HttpPut("{id}/status")]
        public async Task<IActionResult> ChangeStatus(int id, [FromBody] ChangeStatusDto dto)
        {
            try
            {
                var result = await _taskService.ChangeStatusAsync(id, dto);
                if (!result.Success)
                {
                    if (result.Message == "Task not found.")
                        return NotFound(result);
                    return BadRequest(result);
                }
                return Ok(result);
            }
            catch (Exception)
            {
                return StatusCode(500, ApiResponse<object>.FailResponse("An unexpected error occurred."));
            }
        }

        // DELETE /api/tasks/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTask(int id)
        {
            try
            {
                var result = await _taskService.DeleteTaskAsync(id);
                if (!result.Success)
                    return NotFound(result);
                return Ok(result);
            }
            catch (Exception)
            {
                return StatusCode(500, ApiResponse<object>.FailResponse("An unexpected error occurred."));
            }
        }
    }
}
