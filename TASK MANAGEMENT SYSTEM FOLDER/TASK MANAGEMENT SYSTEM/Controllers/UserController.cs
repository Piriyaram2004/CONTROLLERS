using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TASK_MANAGEMENT_SYSTEM.DTOs;
using TASK_MANAGEMENT_SYSTEM.Services.Interfaces;

namespace TASK_MANAGEMENT_SYSTEM.Controllers
{
    [Route("api/[controller]s")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        // GET /api/users
        [HttpGet]
        public async Task<IActionResult> GetAllUsers()
        {
            try
            {
                var result = await _userService.GetAllUsersAsync();
                return Ok(result);
            }
            catch (Exception)
            {
                return StatusCode(500, ApiResponse<object>.FailResponse("An unexpected error occurred."));
            }
        }

        // GET /api/users/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserById(int id)
        {
            try
            {
                var result = await _userService.GetUserByIdAsync(id);
                if (!result.Success)
                    return NotFound(result);
                return Ok(result);
            }
            catch (Exception)
            {
                return StatusCode(500, ApiResponse<object>.FailResponse("An unexpected error occurred."));
            }
        }

        // POST /api/users
        [HttpPost]
        public async Task<IActionResult> AddUser([FromBody] CreateUserDto dto)
        {
            try
            {
                var result = await _userService.AddUserAsync(dto);
                if (!result.Success)
                    return BadRequest(result);
                return CreatedAtAction(nameof(GetUserById), new { id = result.Data!.UserId }, result);
            }
            catch (Exception)
            {
                return StatusCode(500, ApiResponse<object>.FailResponse("An unexpected error occurred."));
            }
        }

        // GET /api/users/{id}/tasks
        [HttpGet("{id}/tasks")]
        public async Task<IActionResult> GetUserWithTasks(int id)
        {
            try
            {
                var result = await _userService.GetUserWithTasksAsync(id);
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

