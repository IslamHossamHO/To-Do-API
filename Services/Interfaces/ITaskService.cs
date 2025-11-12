using To_Do.Models;

namespace To_Do.Services.Interfaces
{
    public interface ITaskService
    {
        Task<TheTask> CreateTask(TheTask task);
        Task<ICollection<TheTask>> GetAllTasks();
        Task<TheTask> GetTaskById(int id);
        Task<TheTask> UpdateTask(TheTask task);
        Task<bool> DeleteTask(int id);
        Task<ICollection<TheTask>> GetTasksByUserId(int userId);
        Task<ICollection<TheTask>> SearchTasks(
            int userId,
            string? title = null,
            DateTime? dueDate = null,
            bool? isCompleted = null,
            TaskPriorities? priority = null,
            bool isAdmin = false
        );
    }
}
