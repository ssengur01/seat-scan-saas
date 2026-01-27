using SeatScan.Core.Entities;

namespace SeatScan.Core.Skills;

public class QRResolutionInput
{
    public string QRCodeValue { get; set; } = string.Empty;
    public string? UserAgent { get; set; }
    public string? IpAddress { get; set; }
}

public class QRResolutionOutput
{
    public bool Success { get; set; }
    public Seat? Seat { get; set; }
    public string? ErrorMessage { get; set; }
}

public interface IQRResolutionSkill : ISkill<QRResolutionInput, QRResolutionOutput>
{
}
