using SaaS.CompanyHub.Entities;

namespace SaaS.CompanyHub_API.Dtos;

/// <summary>
/// DTO for updating an existing project task's details and status.
/// </summary>
public class UpdateTaskRequest
{
    /// <summary>
    /// Updated title of the task.
    /// </summary>
    public required string Title { get; set; }

    /// <summary>
    /// Updated description of the task.
    /// </summary>
    public required string Description { get; set; }

    /// <summary>
    /// Updated status of the task.
    /// </summary>
    public ProjectTaskStatus Status { get; set; }

    /// <summary>
    /// Optional list of user IDs to assign to this task. Replaces all existing assignments when provided.
    /// </summary>
    public List<Guid>? AssignedUserIds { get; set; }
}
