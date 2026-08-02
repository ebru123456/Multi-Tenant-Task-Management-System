using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MultiTenantTaskManagement.Application.DTOs.Project;
using MultiTenantTaskManagement.Application.Services;

namespace MultiTenantTaskManagement.API.Controllers;

[Authorize]
[ApiController]
[Route("api/projects")]
public class ProjectsController : ControllerBase
{
    private readonly IProjectService _projectService;
    private readonly IValidator<CreateProjectDto> _createProjectValidator;

    public ProjectsController(IProjectService projectService, IValidator<CreateProjectDto> createProjectValidator)
    {
        _projectService = projectService;
        _createProjectValidator = createProjectValidator;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _projectService.GetAllProjectsAsync();
        return Ok(result);
    }

    [Authorize(Roles = "Admin,TeamLead")]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateProjectDto dto)
    {
        var validationResult = await _createProjectValidator.ValidateAsync(dto);
        if (!validationResult.IsValid)
        {
            throw new ValidationException(validationResult.Errors);
        }

        var result = await _projectService.CreateProjectAsync(dto);
        return CreatedAtAction(nameof(GetAll), result);
    }
}
