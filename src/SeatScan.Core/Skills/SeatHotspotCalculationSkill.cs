using SeatScan.Core.ValueObjects;

namespace SeatScan.Core.Skills;

public class SeatHotspotCalculationInput
{
    public Guid RoomId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
}

public class SeatHotspotData
{
    public Guid SeatId { get; set; }
    public string SeatName { get; set; } = string.Empty;
    public NormalizedCoordinates? Coordinates { get; set; }
    public int ScanCount { get; set; }
    public double HotspotScore { get; set; }
}

public class SeatHotspotCalculationOutput
{
    public List<SeatHotspotData> Hotspots { get; set; } = new();
    public int TotalScans { get; set; }
}

public interface ISeatHotspotCalculationSkill : ISkill<SeatHotspotCalculationInput, SeatHotspotCalculationOutput>
{
}
