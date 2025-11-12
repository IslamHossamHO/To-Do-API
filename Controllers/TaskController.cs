using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using To_Do.Models;
using To_Do.Services.Interfaces;

namespace To_Do.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class TaskController : ControllerBase
    {
        private readonly ITaskService _taskService;

        public TaskController(ITaskService taskService)
        {
            _taskService = taskService;
        }

        [HttpGet("mytasks")]
        public async Task<IActionResult> GetMyTasks()
        {
            int userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            var tasks = await _taskService.GetTasksByUserId(userId);
            return Ok(tasks);
        }
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAllTasks()
        {
            var tasks = await _taskService.GetAllTasks();
            return Ok(tasks);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetTaskById(int id)
        {
            var task = await _taskService.GetTaskById(id);
            if (task == null) return NotFound();

            int userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            if (task.UserID != userId && !User.IsInRole("Admin"))
                return Forbid();

            return Ok(task);
        }

        [HttpPost]
        public async Task<IActionResult> CreateTask([FromBody] TheTask task)
        {
            int userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            task.UserID = userId;

            var created = await _taskService.CreateTask(task);
            return Ok(created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTask(int id, [FromBody] TheTask task)
        {
            var existing = await _taskService.GetTaskById(id);
            if (existing == null) return NotFound();

            int userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            if (existing.UserID != userId && !User.IsInRole("Admin"))
                return Forbid();

            task.Id = id;
            task.UserID = existing.UserID;
            var updated = await _taskService.UpdateTask(task);
            return Ok(updated);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTask(int id)
        {
            var task = await _taskService.GetTaskById(id);
            if (task == null) return NotFound();

            int userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            if (task.UserID != userId && !User.IsInRole("Admin"))
                return Forbid();

            await _taskService.DeleteTask(id);
            return NoContent();
        }

        [HttpGet("search")]
        public async Task<IActionResult> SearchTasks(
            [FromQuery] string? title,
            [FromQuery] DateTime? dueDate,
            [FromQuery] bool? isCompleted,
            [FromQuery] TaskPriorities? priority
        )
        {
            int userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            bool isAdmin = User.IsInRole("Admin");

            var tasks = await _taskService.SearchTasks(
                userId,
                title,
                dueDate,
                isCompleted,
                priority,
                isAdmin
            );

            return Ok(tasks);
        }

    }
}
