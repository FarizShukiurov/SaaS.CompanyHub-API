namespace SaaS.CompanyHub_API.Dtos;

/// <summary>
/// Response DTO representing a task comment.
/// </summary>
public class CommentResponse
{
    /// <summary>
    /// Unique identifier of the comment.
    /// </summary>
    public required Guid Id { get; set; }

    /// <summary>
    /// The task this comment belongs to.
    /// </summary>
    public required Guid TaskId { get; set; }

    /// <summary>
    /// The text content of the comment.
    /// </summary>
    public required string Text { get; set; }

    /// <summary>
    /// Timestamp when the comment was created.
    /// </summary>
    public required DateTime CreatedAt { get; set; }

    /// <summary>
    /// Full name of the user who authored the comment.
    /// </summary>
    public required string AuthorName { get; set; }

    /// <summary>
    /// Email address of the user who authored the comment.
    /// </summary>
    public required string AuthorEmail { get; set; }
}
