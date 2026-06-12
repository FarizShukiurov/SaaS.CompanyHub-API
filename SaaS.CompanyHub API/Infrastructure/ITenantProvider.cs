namespace SaaS.CompanyHub.Infrastructure;

/// <summary>
/// Interface for resolving the current tenant from the HTTP request context.
/// This is injected into AppDbContext to apply global query filters.
/// </summary>
public interface ITenantProvider
{
    /// <summary>
    /// Gets the current tenant ID from the HTTP request context.
    /// </summary>
    /// <returns>The GUID of the current tenant.</returns>
    Guid GetCurrentTenantId();
}
