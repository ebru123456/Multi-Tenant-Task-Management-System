using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MultiTenantTaskManagement.Application.DTOs.Tasks;
using MultiTenantTaskManagement.Application.Services;
using TaskStatus = MultiTenantTaskManagement.Core.Enums.TaskStatus;

namespace MultiTenantTaskManagement.API.Controllers;

[Authorize]
[ApiController]
[Route("api/tasks")]
public class TasksController : ControllerBase
{
    private readonly ITaskService _taskService;
    private readonly IValidator<CreateTaskDto> _createTaskValidator;

    public TasksController(ITaskService taskService, IValidator<CreateTaskDto> createTaskValidator)
    {
        _taskService = taskService;
        _createTaskValidator = createTaskValidator;
    }

    [Authorize(Roles = "Admin,TeamLead")]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateTaskDto dto)
    {
        var validationResult = await _createTaskValidator.ValidateAsync(dto);
        if (!validationResult.IsValid)
        {
            throw new ValidationException(validationResult.Errors);
        }

        var result = await _taskService.CreateTaskAsync(dto);
        return CreatedAtAction(nameof(GetMyTasks), new { id = result.Id }, result);
    }

    [HttpGet("my-tasks")]
    public async Task<IActionResult> GetMyTasks()
    {
        var result = await _taskService.GetMyTasksAsync();
        return Ok(result);
    }

    [HttpPut("{id}/status")]
    public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] UpdateTaskStatusDto dto)
    {
        if (!Enum.IsDefined(typeof(TaskStatus), dto.Status))
        {
            return BadRequest(new { error = "Geçersiz görev durumu." });
        }

        var result = await _taskService.UpdateTaskStatusAsync(id, dto.Status);
        return Ok(result);
    }

    [HttpGet("project/{projectId}")]
    public async Task<IActionResult> GetByProject(Guid projectId)
    {
        var result = await _taskService.GetTasksByProjectIdAsync(projectId);
        return Ok(result);
    }
}
