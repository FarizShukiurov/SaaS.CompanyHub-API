namespace SaaS.CompanyHub_API.Dtos;

/// <summary>
/// DTO for creating a new project task.
/// </summary>
public class CreateTaskRequest
{
    /// <summary>
    /// Title of the task.
    /// </summary>
    public required string Title { get; set; }

    /// <summary>
    /// Detailed description of the task.
    /// </summary>
    public required string Description { get; set; }

    /// <summary>
    /// Optional list of user IDs to assign to this task.
    /// </summary>
    public List<Guid>? AssignedUserIds { get; set; }
}
