using Microsoft.EntityFrameworkCore;
using To_Do.Data;
using To_Do.Models;
using To_Do.Repositories.Interfaces;

namespace To_Do.Repositories.Implementations
{
    public class TaskRepo : ITaskRepo
    {
        private readonly AppDbContext _context;

        public TaskRepo(AppDbContext context)
        {
            _context = context;
        }

        public async Task CreateTask(TheTask task)
        {
            await _context.Tasks.AddAsync(task);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteTask(TheTask task)
        {
            _context.Tasks.Remove(task);
            await _context.SaveChangesAsync();
        }

        public async Task<ICollection<TheTask>> GetAllTasks()
        {
            return await _context.Tasks.ToListAsync();
        }

        public async Task<TheTask> GetTaskById(int id)
        {
            return await _context.Tasks.FindAsync(id);
        }

        public async Task<ICollection<TheTask>> GetTasksByUserId(int userId)
        {
            return await _context.Tasks.Where(x => x.UserID == userId).ToListAsync();
        }

        public async Task UpdateTask(TheTask task)
        {
            _context.Tasks.Update(task);
            await _context.SaveChangesAsync();
        }
    }
}
