using TaskEntity = MultiTenantTaskManagement.Core.Entities.Task;

namespace MultiTenantTaskManagement.Core.Interfaces;

public interface ITaskRepository : IGenericRepository<TaskEntity>
{
    System.Threading.Tasks.Task<IReadOnlyList<TaskEntity>> GetTasksByProjectAsync(Guid projectId, CancellationToken cancellationToken = default);
    System.Threading.Tasks.Task<IReadOnlyList<TaskEntity>> GetTasksByAssignedUserAsync(Guid userId, CancellationToken cancellationToken = default);
    System.Threading.Tasks.Task<TaskEntity?> GetTaskWithDetailsAsync(Guid id, CancellationToken cancellationToken = default);
}
