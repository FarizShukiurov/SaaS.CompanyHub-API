namespace SaaS.CompanyHub_API.Dtos;

/// <summary>
/// DTO for returning project task data in API responses.
/// </summary>
public class TaskResponse
{
    /// <summary>
    /// Unique identifier of the task.
    /// </summary>
    public required Guid Id { get; set; }

    /// <summary>
    /// Title of the task.
    /// </summary>
    public required string Title { get; set; }

    /// <summary>
    /// Detailed description of the task.
    /// </summary>
    public required string Description { get; set; }

    /// <summary>
    /// Current status of the task.
    /// </summary>
    public required string Status { get; set; }

    /// <summary>
    /// List of user IDs assigned to this task.
    /// </summary>
    public required List<Guid> AssignedUserIds { get; set; }
}
