namespace SaaS.CompanyHub.Entities;

/// <summary>
/// Represents a comment on a project task within a tenant. Comments are isolated by TenantId.
/// </summary>
public class TaskComment : IMustHaveTenant
{
    /// <summary>
    /// Primary key for the task comment.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Foreign key to the project task this comment belongs to.
    /// </summary>
    public Guid TaskId { get; set; }

    /// <summary>
    /// Foreign key to the tenant this comment belongs to.
    /// </summary>
    public Guid TenantId { get; set; }

    /// <summary>
    /// The text content of the comment.
    /// </summary>
    public required string Text { get; set; }

    /// <summary>
    /// Timestamp when the comment was created.
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Foreign key to the user who authored this comment.
    /// </summary>
    public Guid AuthorId { get; set; }

    // Navigation properties
    /// <summary>
    /// Reference to the project task this comment belongs to.
    /// </summary>
    public ProjectTask Task { get; set; } = null!;

    /// <summary>
    /// Reference to the user who authored this comment.
    /// </summary>
    public User Author { get; set; } = null!;

    /// <summary>
    /// Reference to the tenant this comment belongs to.
    /// </summary>
    public Tenant Tenant { get; set; } = null!;
}
