using MultiTenantTaskManagement.Application.DTOs.Tasks;
using TaskStatus = MultiTenantTaskManagement.Core.Enums.TaskStatus;

namespace MultiTenantTaskManagement.Application.Services;

public interface ITaskService
{
    System.Threading.Tasks.Task<TaskDto> CreateTaskAsync(CreateTaskDto dto, CancellationToken cancellationToken = default);
    System.Threading.Tasks.Task<TaskDto> UpdateTaskStatusAsync(Guid taskId, TaskStatus status, CancellationToken cancellationToken = default);
    System.Threading.Tasks.Task<IReadOnlyList<TaskDto>> GetMyTasksAsync(CancellationToken cancellationToken = default);
    System.Threading.Tasks.Task<IReadOnlyList<TaskDto>> GetTasksByProjectIdAsync(Guid projectId, CancellationToken cancellationToken = default);
}
