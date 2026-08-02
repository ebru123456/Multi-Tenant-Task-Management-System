using MultiTenantTaskManagement.Application.Common.Interfaces;
using MultiTenantTaskManagement.Application.DTOs.Tasks;
using MultiTenantTaskManagement.Core.Interfaces;
using TaskEntity = MultiTenantTaskManagement.Core.Entities.Task;
using TaskStatus = MultiTenantTaskManagement.Core.Enums.TaskStatus;

namespace MultiTenantTaskManagement.Application.Services;

public class TaskService : ITaskService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ITenantService _tenantService;

    public TaskService(IUnitOfWork unitOfWork, ITenantService tenantService)
    {
        _unitOfWork = unitOfWork;
        _tenantService = tenantService;
    }

    public async System.Threading.Tasks.Task<TaskDto> CreateTaskAsync(CreateTaskDto dto, CancellationToken cancellationToken = default)
    {
        var tenantId = _tenantService.TenantId;
        var currentUserId = _tenantService.UserId;

        if (!tenantId.HasValue || !currentUserId.HasValue)
        {
            throw new UnauthorizedAccessException("Yetkisiz erişim. Giriş yapmalısınız.");
        }

        // Verify project exists in the same tenant (global query filters handle this automatically)
        var project = await _unitOfWork.Projects.GetByIdAsync(dto.ProjectId, cancellationToken);
        if (project == null)
        {
            throw new KeyNotFoundException("Proje bulunamadı veya bu projeye erişim yetkiniz yok.");
        }

        // Verify assigned user exists in the same tenant (if assigned)
        if (dto.AssignedToUserId.HasValue)
        {
            var assignedUser = await _unitOfWork.Users.GetByIdAsync(dto.AssignedToUserId.Value, cancellationToken);
            if (assignedUser == null)
            {
                throw new ArgumentException("Atanan kullanıcı bulunamadı veya organizasyonunuzda değil.");
            }
        }

        var task = new TaskEntity
        {
            Id = Guid.NewGuid(),
            Title = dto.Title,
            Description = dto.Description,
            Priority = dto.Priority,
            Status = TaskStatus.Todo, // Starts at Todo
            ProjectId = dto.ProjectId,
            OrganizationId = tenantId.Value,
            AssignedToUserId = dto.AssignedToUserId,
            CreatedByUserId = currentUserId.Value,
            DueDate = dto.DueDate,
            CreatedAt = DateTime.UtcNow
        };

        await _unitOfWork.Tasks.AddAsync(task, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // Fetch back with details to return full DTO
        var taskWithDetails = await _unitOfWork.Tasks.GetTaskWithDetailsAsync(task.Id, cancellationToken);
        return MapToDto(taskWithDetails!);
    }

    public async System.Threading.Tasks.Task<TaskDto> UpdateTaskStatusAsync(Guid taskId, TaskStatus status, CancellationToken cancellationToken = default)
    {
        var task = await _unitOfWork.Tasks.GetByIdAsync(taskId, cancellationToken);
        if (task == null)
        {
            throw new KeyNotFoundException("Görev bulunamadı veya bu göreve erişim yetkiniz yok.");
        }

        task.Status = status;
        _unitOfWork.Tasks.Update(task);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var taskWithDetails = await _unitOfWork.Tasks.GetTaskWithDetailsAsync(task.Id, cancellationToken);
        return MapToDto(taskWithDetails!);
    }

    public async System.Threading.Tasks.Task<IReadOnlyList<TaskDto>> GetMyTasksAsync(CancellationToken cancellationToken = default)
    {
        var currentUserId = _tenantService.UserId;
        if (!currentUserId.HasValue)
        {
            throw new UnauthorizedAccessException("Giriş yapmalısınız.");
        }

        var tasks = await _unitOfWork.Tasks.GetTasksByAssignedUserAsync(currentUserId.Value, cancellationToken);
        return tasks.Select(MapToDto).ToList();
    }

    public async System.Threading.Tasks.Task<IReadOnlyList<TaskDto>> GetTasksByProjectIdAsync(Guid projectId, CancellationToken cancellationToken = default)
    {
        // First verify project exists and is in the same tenant
        var project = await _unitOfWork.Projects.GetByIdAsync(projectId, cancellationToken);
        if (project == null)
        {
            throw new KeyNotFoundException("Proje bulunamadı veya bu projeye erişim yetkiniz yok.");
        }

        var tasks = await _unitOfWork.Tasks.GetTasksByProjectAsync(projectId, cancellationToken);
        return tasks.Select(MapToDto).ToList();
    }

    private TaskDto MapToDto(TaskEntity task)
    {
        return new TaskDto
        {
            Id = task.Id,
            Title = task.Title,
            Description = task.Description,
            Priority = task.Priority,
            Status = task.Status,
            ProjectId = task.ProjectId,
            ProjectName = task.Project?.Name ?? string.Empty,
            AssignedToUserId = task.AssignedToUserId,
            AssignedToUserName = task.AssignedToUser?.FullName,
            CreatedByUserId = task.CreatedByUserId,
            CreatedByUserName = task.CreatedByUser?.FullName ?? string.Empty,
            DueDate = task.DueDate,
            CreatedAt = task.CreatedAt
        };
    }
}
