using TaskManagementApi.Models;

namespace TaskManagementApi.Repositories.Interfaces
{
    public interface ITaskRepository
    {
        Task<List<TaskItem>> GetAllByUserIdAsync(int userId);
        Task<TaskItem> GetByIdAsync(int id);
        Task AddAsync(TaskItem task);
        void Delete(TaskItem task);
        Task SaveChangesAsync();
    }
}
