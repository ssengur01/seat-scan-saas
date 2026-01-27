using SeatScan.Core.Enums;

namespace SeatScan.Core.Contexts;

public class SecurityContext
{
    public Guid? UserId { get; set; }
    public string? Email { get; set; }
    public UserRole Role { get; set; }
    public Guid? TenantId { get; set; }
    public bool IsAuthenticated { get; set; }
    public List<string> Permissions { get; set; } = new();

    public static SecurityContext Anonymous()
    {
        return new SecurityContext
        {
            Role = UserRole.Public,
            IsAuthenticated = false
        };
    }

    public static SecurityContext Authenticated(Guid userId, string email, UserRole role, Guid tenantId)
    {
        return new SecurityContext
        {
            UserId = userId,
            Email = email,
            Role = role,
            TenantId = tenantId,
            IsAuthenticated = true
        };
    }

    public SecurityContext WithPermissions(params string[] permissions)
    {
        Permissions.AddRange(permissions);
        return this;
    }

    public bool HasPermission(string permission)
    {
        return Permissions.Contains(permission);
    }

    public bool HasRole(UserRole role)
    {
        return Role == role;
    }

    public bool HasRoleOrHigher(UserRole minimumRole)
    {
        return Role <= minimumRole;
    }
}
