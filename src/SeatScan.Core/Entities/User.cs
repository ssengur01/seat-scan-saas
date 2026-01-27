using SeatScan.Core.Common;
using SeatScan.Core.Enums;

namespace SeatScan.Core.Entities;

public class User : TenantEntity
{
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public UserRole Role { get; set; } = UserRole.TenantUser;
    public bool IsActive { get; set; } = true;
    public DateTime? LastLoginAt { get; set; }

    public Tenant Tenant { get; set; } = null!;

    public string FullName => $"{FirstName} {LastName}".Trim();
}
