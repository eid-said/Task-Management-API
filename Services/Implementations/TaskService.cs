using AutoMapper;
using TaskManagementApi.DTOs;
using TaskManagementApi.Models;
using TaskManagementApi.Repositories.Interfaces;
using TaskManagementApi.Services.Interfaces;

namespace TaskManagementApi.Services.Implementations
{
    public class TaskService : ITaskService
    {
        private readonly ITaskRepository _repo;
        private readonly IMapper _mapper;

        public TaskService(ITaskRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<List<TaskDto>> GetAllAsync(int userId)
        {
            var tasks = await _repo.GetAllByUserIdAsync(userId);
            return _mapper.Map<List<TaskDto>>(tasks);
        }

        public async Task<TaskDto> GetByIdAsync(int id, int userId)
        {
            var task = await _repo.GetByIdAsync(id);
            if (task == null || task.UserId != userId) return null;
            return _mapper.Map<TaskDto>(task);
        }

        public async Task<TaskDto> CreateAsync(CreateTaskDto dto, int userId)
        {
            var task = _mapper.Map<TaskItem>(dto);
            task.UserId = userId;

            await _repo.AddAsync(task);
            await _repo.SaveChangesAsync();

            return _mapper.Map<TaskDto>(task);
        }

        public async Task<TaskDto> UpdateAsync(int id, UpdateTaskDto dto, int userId)
        {
            var task = await _repo.GetByIdAsync(id);
            if (task == null || task.UserId != userId) return null;

            _mapper.Map(dto, task);
            await _repo.SaveChangesAsync();

            return _mapper.Map<TaskDto>(task);
        }

        public async Task<bool> DeleteAsync(int id, int userId)
        {
            var task = await _repo.GetByIdAsync(id);
            if (task == null || task.UserId != userId) return false;

            _repo.Delete(task);
            await _repo.SaveChangesAsync();
            return true;
        }
    }
}
