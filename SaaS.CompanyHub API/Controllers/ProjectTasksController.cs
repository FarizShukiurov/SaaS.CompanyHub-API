using System.Security.Claims;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SaaS.CompanyHub.Entities;
using SaaS.CompanyHub.Infrastructure;
using SaaS.CompanyHub_API.Dtos;
using SaaS.CompanyHub_API.Exceptions;

namespace SaaS.CompanyHub_API.Controllers;

[ApiController]
[Route("api/tasks")]
[Authorize]
public class ProjectTasksController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly ITenantProvider _tenantProvider;
    private readonly IValidator<CreateTaskRequest> _createTaskValidator;
    private readonly IValidator<UpdateTaskRequest> _updateTaskValidator;

    /// <summary>
    /// Initializes a new instance of the ProjectTasksController.
    /// </summary>
    /// <param name="context">The application database context.</param>
    /// <param name="tenantProvider">Service to resolve the current tenant ID.</param>
    /// <param name="createTaskValidator">Validator for create task requests.</param>
    /// <param name="updateTaskValidator">Validator for update task requests.</param>
    public ProjectTasksController(
        AppDbContext context,
        ITenantProvider tenantProvider,
        IValidator<CreateTaskRequest> createTaskValidator,
        IValidator<UpdateTaskRequest> updateTaskValidator)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _tenantProvider = tenantProvider ?? throw new ArgumentNullException(nameof(tenantProvider));
        _createTaskValidator = createTaskValidator ?? throw new ArgumentNullException(nameof(createTaskValidator));
        _updateTaskValidator = updateTaskValidator ?? throw new ArgumentNullException(nameof(updateTaskValidator));
    }

    /// <summary>
    /// Creates a new project task for the current tenant.
    /// </summary>
    /// <param name="request">Request containing task title and description.</param>
    /// <returns>The created task with assigned ID and status.</returns>
    [HttpPost, Authorize(Roles = "Admin")]
    public async Task<IActionResult> CreateTaskAsync([FromBody] CreateTaskRequest request)
    {
        // Validate the request
        var validationResult = await _createTaskValidator.ValidateAsync(request);
        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(e => e.ErrorMessage).ToArray());
            return BadRequest(new { errors });
        }

        try
        {
            var tenantId = _tenantProvider.GetCurrentTenantId();

            if (request.AssignedUserIds is { Count: > 0 })
            {
                var validatedIds = await ValidateUserIdsAsync(request.AssignedUserIds);
                if (validatedIds is null)
                    return BadRequest(new { message = "One or more provided User IDs are invalid or do not belong to your organization." });
            }

            var task = new ProjectTask
            {
                Id = Guid.NewGuid(),
                TenantId = tenantId,
                Title = request.Title,
                Description = request.Description,
                Status = "To Do"
            };

            _context.ProjectTasks.Add(task);
            await _context.SaveChangesAsync();

            if (request.AssignedUserIds is { Count: > 0 })
            {
                var assignments = request.AssignedUserIds.Select(userId => new TaskAssignment
                {
                    TaskId = task.Id,
                    UserId = userId,
                    TenantId = tenantId
                });
                await _context.TaskAssignments.AddRangeAsync(assignments);
                await _context.SaveChangesAsync();
            }

            var response = new TaskResponse
            {
                Id = task.Id,
                Title = task.Title,
                Description = task.Description,
                Status = task.Status,
                AssignedUserIds = request.AssignedUserIds ?? new List<Guid>()
            };

            return StatusCode(201, response);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "An error occurred while creating the task.", error = ex.Message });
        }
    }

    /// <summary>
    /// Retrieves all project tasks for the current tenant.
    /// Data isolation is automatically handled by global query filters.
    /// </summary>
    /// <returns>List of tasks for the current tenant.</returns>
    [HttpGet]
    public async Task<IActionResult> GetTasksAsync()
    {
        try
        {
            var tasks = await _context.ProjectTasks.Include(t => t.Assignments).ToListAsync();

            var response = tasks.Select(t => new TaskResponse
            {
                Id = t.Id,
                Title = t.Title,
                Description = t.Description,
                Status = t.Status,
                AssignedUserIds = t.Assignments.Select(a => a.UserId).ToList()
            }).ToList();

            return Ok(response);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "An error occurred while retrieving tasks.", error = ex.Message });
        }
    }

    /// <summary>
    /// Updates the title, description, and status of an existing project task.
    /// The global query filter ensures a task belonging to another tenant resolves to null.
    /// A ResourceNotFoundException is thrown in that case and handled centrally by
    /// GlobalExceptionHandler, which returns a 404 Problem Details response.
    /// </summary>
    /// <param name="id">The unique identifier of the task to update.</param>
    /// <param name="request">Request containing the updated title, description, and status.</param>
    /// <returns>The updated task on success.</returns>
    [HttpPut("{id:guid}"), Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateTaskAsync(Guid id, [FromBody] UpdateTaskRequest request)
    {
        var validationResult = await _updateTaskValidator.ValidateAsync(request);
        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(e => e.ErrorMessage).ToArray());
            return BadRequest(new { errors });
        }

        var task = await _context.ProjectTasks
            .Include(t => t.Assignments)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (task is null)
            throw new ResourceNotFoundException($"Task with ID '{id}' was not found.");

        if (request.AssignedUserIds is { Count: > 0 })
        {
            var validatedIds = await ValidateUserIdsAsync(request.AssignedUserIds);
            if (validatedIds is null)
                return BadRequest(new { message = "One or more provided User IDs are invalid or do not belong to your organization." });
        }

        task.Title = request.Title;
        task.Description = request.Description;
        task.Status = request.Status switch
        {
            ProjectTaskStatus.ToDo => "To Do",
            ProjectTaskStatus.InProgress => "In Progress",
            ProjectTaskStatus.Done => "Done",
            _ => task.Status
        };

        if (request.AssignedUserIds is not null)
        {
            _context.TaskAssignments.RemoveRange(task.Assignments);
            var tenantId = _tenantProvider.GetCurrentTenantId();
            var newAssignments = request.AssignedUserIds.Select(userId => new TaskAssignment
            {
                TaskId = task.Id,
                UserId = userId,
                TenantId = tenantId
            });
            await _context.TaskAssignments.AddRangeAsync(newAssignments);
        }

        await _context.SaveChangesAsync();

        var response = new TaskResponse
        {
            Id = task.Id,
            Title = task.Title,
            Description = task.Description,
            Status = task.Status,
            AssignedUserIds = request.AssignedUserIds ?? task.Assignments.Select(a => a.UserId).ToList()
        };

        return Ok(response);
    }

    /// <summary>
    /// Returns tasks assigned to the currently authenticated employee,
    /// filtered to the current tenant via the Global Query Filter.
    /// </summary>
    [HttpGet("my-tasks")]
    public async Task<IActionResult> GetMyTasksAsync()
    {
        try
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userIdClaim is null || !Guid.TryParse(userIdClaim, out var userId))
                return Unauthorized(new { message = "User identity could not be determined." });

            var tasks = await _context.ProjectTasks
                .Include(t => t.Assignments)
                .Where(t => t.Assignments.Any(a => a.UserId == userId))
                .ToListAsync();

            var response = tasks.Select(t => new TaskResponse
            {
                Id = t.Id,
                Title = t.Title,
                Description = t.Description,
                Status = t.Status,
                AssignedUserIds = t.Assignments.Select(a => a.UserId).ToList()
            }).ToList();

            return Ok(response);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "An error occurred while retrieving your tasks.", error = ex.Message });
        }
    }

    private async Task<List<Guid>?> ValidateUserIdsAsync(List<Guid>? userIds)
    {
        if (userIds is null || userIds.Count == 0)
            return userIds;

        var existingIds = await _context.Users
            .Where(u => userIds.Contains(u.Id))
            .Select(u => u.Id)
            .ToListAsync();

        var invalidIds = userIds.Except(existingIds).ToList();
        if (invalidIds.Count > 0)
            return null;

        return userIds;
    }
}
