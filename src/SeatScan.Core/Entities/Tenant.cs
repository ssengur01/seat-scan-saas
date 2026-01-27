using SeatScan.Core.Common;
using SeatScan.Core.ValueObjects;

namespace SeatScan.Core.Entities;

public class Tenant : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public TenantSlug Slug { get; set; } = null!;
    public string? LogoUrl { get; set; }
    public bool IsActive { get; set; } = true;
    public string? ContactEmail { get; set; }
    public string? ContactPhone { get; set; }
    public string? Address { get; set; }
    public DateTime? SubscriptionExpiresAt { get; set; }

    public ICollection<User> Users { get; set; } = new List<User>();
    public ICollection<Venue> Venues { get; set; } = new List<Venue>();
}
