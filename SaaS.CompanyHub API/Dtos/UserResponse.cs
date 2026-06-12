namespace SaaS.CompanyHub_API.Dtos;

/// <summary>
/// DTO representing a user returned by the API.
/// </summary>
public class UserResponse
{
    /// <summary>
    /// Unique identifier for the user.
    /// </summary>
    public required Guid Id { get; set; }

    /// <summary>
    /// User's email address.
    /// </summary>
    public required string Email { get; set; }

    /// <summary>
    /// User's first name.
    /// </summary>
    public required string FirstName { get; set; }

    /// <summary>
    /// User's last name.
    /// </summary>
    public required string LastName { get; set; }

    /// <summary>
    /// User's role within the tenant.
    /// </summary>
    public required string Role { get; set; }
}
