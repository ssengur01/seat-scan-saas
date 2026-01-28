namespace SeatScan.Core.DTOs;

public class AuthResponse
{
    public string Token { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string TenantSlug { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
}
