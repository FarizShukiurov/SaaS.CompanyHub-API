namespace SaaS.CompanyHub.Entities;

/// <summary>
/// Represents a project task within a tenant. Tasks are isolated by TenantId.
/// </summary>
public class ProjectTask : IMustHaveTenant
{
    /// <summary>
    /// Primary key for the project task.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Foreign key to the tenant this task belongs to.
    /// </summary>
    public Guid TenantId { get; set; }

    /// <summary>
    /// Title of the project task.
    /// </summary>
    public required string Title { get; set; }

    /// <summary>
    /// Detailed description of the project task.
    /// </summary>
    public required string Description { get; set; }

    /// <summary>
    /// Current status of the task (e.g., "To Do", "In Progress", "Done").
    /// </summary>
    public string Status { get; set; } = "To Do";

    /// <summary>
    /// Timestamp when the task was created.
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    /// <summary>
    /// Reference to the tenant this task belongs to.
    /// </summary>
    public Tenant Tenant { get; set; } = null!;

    /// <summary>
    /// Collection of assignments linking this task to users.
    /// </summary>
    public ICollection<TaskAssignment> Assignments { get; set; } = new List<TaskAssignment>();

    /// <summary>
    /// Collection of comments on this task.
    /// </summary>
    public ICollection<TaskComment> Comments { get; set; } = new List<TaskComment>();
}
