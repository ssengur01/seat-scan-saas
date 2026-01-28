using SeatScan.Core.Enums;

namespace SeatScan.Core.DTOs;

public class SeatDto
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public Guid RoomId { get; set; }
    public string PublicId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string QRCodeValue { get; set; } = string.Empty;
    public SeatStatus Status { get; set; }
    public CoordinatesDto? Coordinates { get; set; }
}

public class CreateSeatDto
{
    public Guid RoomId { get; set; }
    public string Name { get; set; } = string.Empty;
    public CoordinatesDto? Coordinates { get; set; }
}

public class UpdateSeatDto
{
    public Guid? RoomId { get; set; }
    public string? Name { get; set; }
    public SeatStatus? Status { get; set; }
    public CoordinatesDto? Coordinates { get; set; }
}
