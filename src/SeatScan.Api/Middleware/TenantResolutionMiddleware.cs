using SeatScan.Core.Interfaces;
using System.Security.Claims;

namespace SeatScan.Api.Middleware;

public class TenantResolutionMiddleware
{
    private readonly RequestDelegate _next;

    public TenantResolutionMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, ITenantContext tenantContext)
    {
        if (context.User.Identity?.IsAuthenticated == true)
        {
            var tenantIdClaim = context.User.FindFirst("TenantId")?.Value;
            var tenantSlugClaim = context.User.FindFirst("TenantSlug")?.Value;

            if (!string.IsNullOrEmpty(tenantIdClaim) && Guid.TryParse(tenantIdClaim, out var tenantId))
            {
                tenantContext.SetTenant(tenantId, tenantSlugClaim ?? string.Empty);
            }
        }

        await _next(context);
    }
}
