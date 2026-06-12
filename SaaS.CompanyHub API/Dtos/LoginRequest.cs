namespace SaaS.CompanyHub_API.Dtos;

/// <summary>
/// DTO for user login.
/// </summary>
public class LoginRequest
{
    /// <summary>
    /// User's email address.
    /// </summary>
    public required string Email { get; set; }

    /// <summary>
    /// User's password (will be verified against the hashed password in the database).
    /// </summary>
    public required string Password { get; set; }
}
