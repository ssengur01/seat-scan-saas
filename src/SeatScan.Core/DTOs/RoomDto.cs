namespace SeatScan.Core.DTOs;

public class RoomDto
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public Guid VenueId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int? Capacity { get; set; }
    public string? LayoutImageUrl { get; set; }
    public bool IsActive { get; set; }
}

public class CreateRoomDto
{
    public Guid VenueId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int? Capacity { get; set; }
}

public class UpdateRoomDto
{
    public Guid? VenueId { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; }
    public int? Capacity { get; set; }
    public string? LayoutImageUrl { get; set; }
    public bool? IsActive { get; set; }
}
