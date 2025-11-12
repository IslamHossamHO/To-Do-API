using Microsoft.EntityFrameworkCore;
using To_Do.Models;
using To_Do.Repositories.Interfaces;
using To_Do.Services.Interfaces;

namespace To_Do.Services.Implementations
{
    public class TaskService : ITaskService
    {
        private readonly ITaskRepo _taskRepo;

        public TaskService(ITaskRepo taskRepo)
        {
            _taskRepo = taskRepo;
        }

        public async Task<TheTask> CreateTask(TheTask task)
        {
            task.CreatedAt = DateTime.UtcNow;
            await _taskRepo.CreateTask(task);
            return task;
        }

        public async Task<ICollection<TheTask>> GetAllTasks()
        {
            return await _taskRepo.GetAllTasks();
        }

        public async Task<TheTask?> GetTaskById(int id)
        {
            return await _taskRepo.GetTaskById(id);
        }

        public async Task<TheTask> UpdateTask(TheTask task)
        {
            var existing = await _taskRepo.GetTaskById(task.Id);
            if (existing == null) return null;

            existing.Title = task.Title;
            existing.Description = task.Description;
            existing.DueDate = task.DueDate;
            existing.IsCompleted = task.IsCompleted;
            existing.Priority = task.Priority;

            await _taskRepo.UpdateTask(existing);
            return existing;
        }

        public async Task<bool> DeleteTask(int id)
        {
            var task = await _taskRepo.GetTaskById(id);
            if (task == null) return false;

            await _taskRepo.DeleteTask(task);
            return true;
        }

        public async Task<ICollection<TheTask>> GetTasksByUserId(int userId)
        {
            return await _taskRepo.GetTasksByUserId(userId);
        }

        public async Task<ICollection<TheTask>> SearchTasks(
            int userId,
            string? title = null,
            DateTime? dueDate = null,
            bool? isCompleted = null,
            TaskPriorities? priority = null,
            bool isAdmin = false
            )
        {
            var tasks = await _taskRepo.GetAllTasks();

            if (!isAdmin)
                tasks = tasks.Where(t => t.UserID == userId).ToList();

            if (!string.IsNullOrWhiteSpace(title))
                tasks = tasks.Where(t => t.Title.Contains(title, StringComparison.OrdinalIgnoreCase)).ToList();

            if (dueDate.HasValue)
                tasks = tasks.Where(t => t.DueDate.Date == dueDate.Value.Date).ToList();

            if (isCompleted.HasValue)
                tasks = tasks.Where(t => t.IsCompleted == isCompleted.Value).ToList();

            if (priority.HasValue)
                tasks = tasks.Where(t => t.Priority == priority.Value).ToList();

            return tasks.ToList();
        }

    }
}
