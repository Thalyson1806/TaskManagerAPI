using TaskManagerAPI.DTOs;

namespace TaskManagerAPI.Services.Interfaces
{
    public interface ITaskService
    {
        Task<IEnumerable<TaskDto>> GetAllAsync(int userId);
        Task<TaskDto?> GetByIdAsync(int taskId, int userId);
        Task<TaskDto> CreateAsync(CreateTaskRequest request, int userId);
        Task<TaskDto?> UpdateAsync(int taskId, UpdateTaskRequest request, int userId);
        Task<bool> DeleteAsync(int taskId, int userId);
    }
}
