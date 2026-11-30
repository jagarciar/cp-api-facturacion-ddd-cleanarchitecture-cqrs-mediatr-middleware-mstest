namespace TaskManagement.Application.Interfaces
{
    public interface ITaskRepository
    {
        Task<TaskManagement.Domain.Entities.Task?> GetTaskByIdAsync(Guid id);
        Task<List<TaskManagement.Domain.Entities.Task>> GetAllTasksAsync();
        Task<TaskManagement.Domain.Entities.Task> CreateTaskAsync(TaskManagement.Domain.Entities.Task task);
        Task<bool> DeleteTaskAsync(Guid id);
        Task<TaskManagement.Domain.Entities.Task> UpdateTaskAsync(TaskManagement.Domain.Entities.Task task);

    }
}
