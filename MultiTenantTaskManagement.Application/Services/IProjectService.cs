using MultiTenantTaskManagement.Application.DTOs.Project;

namespace MultiTenantTaskManagement.Application.Services;

public interface IProjectService
{
    System.Threading.Tasks.Task<ProjectDto> CreateProjectAsync(CreateProjectDto dto, CancellationToken cancellationToken = default);
    System.Threading.Tasks.Task<IReadOnlyList<ProjectDto>> GetAllProjectsAsync(CancellationToken cancellationToken = default);
}
