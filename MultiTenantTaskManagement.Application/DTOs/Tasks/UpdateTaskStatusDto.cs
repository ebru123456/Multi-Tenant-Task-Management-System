using TaskStatus = MultiTenantTaskManagement.Core.Enums.TaskStatus;

namespace MultiTenantTaskManagement.Application.DTOs.Tasks;

public class UpdateTaskStatusDto
{
    public TaskStatus Status { get; set; }
}
