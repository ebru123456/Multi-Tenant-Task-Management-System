using MultiTenantTaskManagement.Application.Common.Interfaces;
using MultiTenantTaskManagement.Application.DTOs.Project;
using MultiTenantTaskManagement.Core.Entities;
using MultiTenantTaskManagement.Core.Interfaces;

namespace MultiTenantTaskManagement.Application.Services;

public class ProjectService : IProjectService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ITenantService _tenantService;

    public ProjectService(IUnitOfWork unitOfWork, ITenantService tenantService)
    {
        _unitOfWork = unitOfWork;
        _tenantService = tenantService;
    }

    public async System.Threading.Tasks.Task<ProjectDto> CreateProjectAsync(CreateProjectDto dto, CancellationToken cancellationToken = default)
    {
        var tenantId = _tenantService.TenantId;
        if (!tenantId.HasValue)
        {
            throw new UnauthorizedAccessException("Organizasyon bilgisi bulunamadı.");
        }

        var project = new Project
        {
            Id = Guid.NewGuid(),
            Name = dto.Name,
            Description = dto.Description,
            OrganizationId = tenantId.Value,
            CreatedAt = DateTime.UtcNow
        };

        await _unitOfWork.Projects.AddAsync(project, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new ProjectDto
        {
            Id = project.Id,
            Name = project.Name,
            Description = project.Description,
            CreatedAt = project.CreatedAt
        };
    }

    public async System.Threading.Tasks.Task<IReadOnlyList<ProjectDto>> GetAllProjectsAsync(CancellationToken cancellationToken = default)
    {
        // Global query filter automatically filters by OrganizationId
        var projects = await _unitOfWork.Projects.GetAllAsync(cancellationToken);

        return projects.Select(p => new ProjectDto
        {
            Id = p.Id,
            Name = p.Name,
            Description = p.Description,
            CreatedAt = p.CreatedAt
        }).ToList();
    }
}
