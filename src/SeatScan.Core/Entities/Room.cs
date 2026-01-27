using SeatScan.Core.Common;

namespace SeatScan.Core.Entities;

public class Room : TenantEntity
{
    public Guid VenueId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int? Capacity { get; set; }
    public string? LayoutImageUrl { get; set; }
    public bool IsActive { get; set; } = true;

    public Venue Venue { get; set; } = null!;
    public ICollection<Seat> Seats { get; set; } = new List<Seat>();
}
