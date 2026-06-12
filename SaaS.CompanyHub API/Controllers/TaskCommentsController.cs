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
[Route("api/comments")]
[Authorize]
public class TaskCommentsController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly ITenantProvider _tenantProvider;
    private readonly IValidator<CreateCommentRequest> _createCommentValidator;

    /// <summary>
    /// Initializes a new instance of the TaskCommentsController.
    /// </summary>
    /// <param name="context">The application database context.</param>
    /// <param name="tenantProvider">Service to resolve the current tenant ID.</param>
    /// <param name="createCommentValidator">Validator for create comment requests.</param>
    public TaskCommentsController(
        AppDbContext context,
        ITenantProvider tenantProvider,
        IValidator<CreateCommentRequest> createCommentValidator)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _tenantProvider = tenantProvider ?? throw new ArgumentNullException(nameof(tenantProvider));
        _createCommentValidator = createCommentValidator ?? throw new ArgumentNullException(nameof(createCommentValidator));
    }

    /// <summary>
    /// Creates a new comment on the specified project task for the current tenant.
    /// Only admins or users assigned to the task may comment.
    /// The global query filter ensures a task belonging to another tenant will
    /// resolve to null, which is treated as NotFound to prevent data leaks.
    /// </summary>
    /// <param name="taskId">The unique identifier of the parent task.</param>
    /// <param name="request">Request containing the comment text.</param>
    /// <returns>The created comment with author details.</returns>
    [HttpPost("task/{taskId:guid}")]
    public async Task<IActionResult> CreateTaskCommentAsync(Guid taskId, [FromBody] CreateCommentRequest request)
    {
        var validationResult = await _createCommentValidator.ValidateAsync(request);
        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(e => e.ErrorMessage).ToArray());
            return BadRequest(new { errors });
        }

        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub");

        if (userIdClaim is null || !Guid.TryParse(userIdClaim, out var userId))
            return Unauthorized(new { message = "User identity could not be determined." });

        var role = User.FindFirstValue(ClaimTypes.Role);

        try
        {
            var task = await _context.ProjectTasks
                .Include(t => t.Assignments)
                .FirstOrDefaultAsync(t => t.Id == taskId);

            if (task is null)
                throw new ResourceNotFoundException($"Task with ID '{taskId}' was not found.");

            if (role != "Admin" && !task.Assignments.Any(a => a.UserId == userId))
                return StatusCode(403, new { message = "You are not assigned to this task." });

            var comment = new TaskComment
            {
                Id = Guid.NewGuid(),
                TaskId = taskId,
                AuthorId = userId,
                TenantId = _tenantProvider.GetCurrentTenantId(),
                Text = request.Text,
                CreatedAt = DateTime.UtcNow
            };

            _context.TaskComments.Add(comment);
            await _context.SaveChangesAsync();

            var author = await _context.Users.FindAsync(userId);

            var response = new CommentResponse
            {
                Id = comment.Id,
                TaskId = comment.TaskId,
                Text = comment.Text,
                CreatedAt = comment.CreatedAt,
                AuthorName = author is not null
                    ? $"{author.FirstName} {author.LastName}"
                    : userIdClaim,
                AuthorEmail = author?.Email ?? string.Empty
            };

            return StatusCode(201, response);
        }
        catch (ResourceNotFoundException)
        {
            throw;
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "An error occurred while creating the comment.", error = ex.Message });
        }
    }

    /// <summary>
    /// Retrieves all comments for the specified project task for the current tenant.
    /// Data isolation is automatically handled by global query filters.
    /// </summary>
    /// <param name="taskId">The unique identifier of the parent task.</param>
    /// <returns>List of comments for the specified task, ordered by most recent first.</returns>
    [HttpGet("task/{taskId:guid}")]
    public async Task<IActionResult> GetCommentsForTaskAsync(Guid taskId)
    {
        try
        {
            var taskExists = await _context.ProjectTasks.AnyAsync(t => t.Id == taskId);

            if (!taskExists)
                throw new ResourceNotFoundException($"Task with ID '{taskId}' was not found.");

            var comments = await _context.TaskComments
                .Include(c => c.Author)
                .Where(c => c.TaskId == taskId)
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();

            var response = comments.Select(c => new CommentResponse
            {
                Id = c.Id,
                TaskId = c.TaskId,
                Text = c.Text,
                CreatedAt = c.CreatedAt,
                AuthorName = $"{c.Author.FirstName} {c.Author.LastName}",
                AuthorEmail = c.Author.Email
            }).ToList();

            return Ok(response);
        }
        catch (ResourceNotFoundException)
        {
            throw;
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "An error occurred while retrieving comments.", error = ex.Message });
        }
    }
}
