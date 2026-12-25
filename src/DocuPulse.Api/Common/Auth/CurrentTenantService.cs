using System.Security.Claims;

namespace DocuPulse.Api.Common.Auth;

public sealed class CurrentTenantService(IHttpContextAccessor httpContextAccessor) : ICurrentTenantService
{
    private ClaimsPrincipal? Principal => httpContextAccessor.HttpContext?.User;

    public Guid? TenantId =>
        Guid.TryParse(Principal?.FindFirstValue("tenant_id"), out var tid) ? tid : null;

    public Guid? UserId =>
        Guid.TryParse(Principal?.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? Principal?.FindFirstValue("sub"), out var uid)
            ? uid
            : null;

    public string? Role => Principal?.FindFirstValue(ClaimTypes.Role)
        ?? Principal?.FindFirstValue("role");

    public bool HasTenant => TenantId is Guid tid && tid != Guid.Empty;
}
