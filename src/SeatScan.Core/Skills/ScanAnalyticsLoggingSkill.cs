namespace SeatScan.Core.Skills;

public class ScanAnalyticsLoggingInput
{
    public Guid SeatId { get; set; }
    public Guid TenantId { get; set; }
    public string? UserAgent { get; set; }
    public string? IpAddress { get; set; }
    public DateTime ScannedAt { get; set; }
}

public class ScanAnalyticsLoggingOutput
{
    public bool Success { get; set; }
    public Guid? ScanId { get; set; }
    public string? ErrorMessage { get; set; }
}

public interface IScanAnalyticsLoggingSkill : ISkill<ScanAnalyticsLoggingInput, ScanAnalyticsLoggingOutput>
{
}
