namespace SaaS.CompanyHub_API.Dtos;

/// <summary>
/// Request DTO for creating a new comment on a project task.
/// </summary>
public class CreateCommentRequest
{
    /// <summary>
    /// The text content of the comment.
    /// </summary>
    public string Text { get; set; } = string.Empty;
}
