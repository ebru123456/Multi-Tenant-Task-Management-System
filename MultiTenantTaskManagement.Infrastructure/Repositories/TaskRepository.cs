using Microsoft.EntityFrameworkCore;
using MultiTenantTaskManagement.Core.Interfaces;
using MultiTenantTaskManagement.Infrastructure.Data;
using TaskEntity = MultiTenantTaskManagement.Core.Entities.Task;

namespace MultiTenantTaskManagement.Infrastructure.Repositories;

public class TaskRepository : GenericRepository<TaskEntity>, ITaskRepository
{
    public TaskRepository(AppDbContext context) : base(context)
    {
    }

    public async System.Threading.Tasks.Task<IReadOnlyList<TaskEntity>> GetTasksByProjectAsync(Guid projectId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(t => t.AssignedToUser)
            .Include(t => t.CreatedByUser)
            .Where(t => t.ProjectId == projectId)
            .ToListAsync(cancellationToken);
    }

    public async System.Threading.Tasks.Task<IReadOnlyList<TaskEntity>> GetTasksByAssignedUserAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(t => t.Project)
            .Include(t => t.CreatedByUser)
            .Where(t => t.AssignedToUserId == userId)
            .ToListAsync(cancellationToken);
    }

    public async System.Threading.Tasks.Task<TaskEntity?> GetTaskWithDetailsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(t => t.Project)
            .Include(t => t.AssignedToUser)
            .Include(t => t.CreatedByUser)
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
    }
}
