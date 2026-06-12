using System.Security.Claims;
using Microsoft.AspNetCore.Http;

namespace SaaS.CompanyHub.Infrastructure;

/// <summary>
/// Implementation of ITenantProvider that extracts the tenant ID from the HTTP context claims.
/// The tenant ID is expected to be present as a "tenantId" claim in the authenticated user's principal.
/// Returns Guid.Empty if the user is not authenticated or the claim is missing.
/// </summary>
public class HttpTenantProvider : ITenantProvider
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    /// <summary>
    /// Initializes a new instance of the HttpTenantProvider.
    /// </summary>
    /// <param name="httpContextAccessor">Service to access the current HTTP context.</param>
    public HttpTenantProvider(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor ?? throw new ArgumentNullException(nameof(httpContextAccessor));
    }

    /// <summary>
    /// Extracts the current tenant ID from the "tenantId" claim in the HTTP context.
    /// Returns Guid.Empty if the user is not authenticated or the claim is missing.
    /// </summary>
    /// <returns>The GUID of the current tenant, or Guid.Empty if not authenticated.</returns>
    public Guid GetCurrentTenantId()
    {
        var httpContext = _httpContextAccessor.HttpContext;
        if (httpContext == null)
        {
            return Guid.Empty;
        }

        var tenantIdClaim = httpContext.User.FindFirst("tenantId");
        if (tenantIdClaim == null || string.IsNullOrWhiteSpace(tenantIdClaim.Value))
        {
            return Guid.Empty;
        }

        if (Guid.TryParse(tenantIdClaim.Value, out var tenantId))
        {
            return tenantId;
        }

        return Guid.Empty;
    }
}

