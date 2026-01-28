namespace SeatScan.Core.DTOs;

public class SeatDetailResponse
{
    public string PublicId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public CoordinatesDto? Coordinates { get; set; }
    public string RoomName { get; set; } = string.Empty;
    public string VenueName { get; set; } = string.Empty;
    public List<SeatFeatureDto> Features { get; set; } = new();
    public string? MetadataJson { get; set; }
}

public class CoordinatesDto
{
    public double X { get; set; }
    public double Y { get; set; }
    public double Width { get; set; }
    public double Height { get; set; }
}

public class SeatFeatureDto
{
    public string Name { get; set; } = string.Empty;
    public string? Value { get; set; }
    public string? IconUrl { get; set; }
}
