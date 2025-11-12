using To_Do.Models;

namespace To_Do.Repositories.Interfaces
{
    public interface ITaskRepo
    {
        Task<ICollection<TheTask>> GetAllTasks();
        Task<TheTask> GetTaskById(int id);
        Task CreateTask(TheTask task);
        Task UpdateTask(TheTask task);
        Task DeleteTask(TheTask task);
        Task<ICollection<TheTask>> GetTasksByUserId(int userId);
    }
}
