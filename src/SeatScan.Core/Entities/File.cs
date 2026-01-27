using SeatScan.Core.Common;

namespace SeatScan.Core.Entities;

public class File : TenantEntity
{
    public string FileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public long SizeInBytes { get; set; }
    public string StoragePath { get; set; } = string.Empty;
    public string? PublicUrl { get; set; }
    public Guid? UploadedByUserId { get; set; }

    public User? UploadedBy { get; set; }
}
