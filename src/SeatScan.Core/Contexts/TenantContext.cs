namespace SeatScan.Core.Contexts;

public class TenantContext
{
    public Guid TenantId { get; set; }
    public string TenantSlug { get; set; } = string.Empty;
    public string TenantName { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public Dictionary<string, object> Settings { get; set; } = new();

    public static TenantContext Create(Guid tenantId, string tenantSlug, string tenantName)
    {
        return new TenantContext
        {
            TenantId = tenantId,
            TenantSlug = tenantSlug,
            TenantName = tenantName,
            IsActive = true
        };
    }

    public TenantContext WithSetting(string key, object value)
    {
        Settings[key] = value;
        return this;
    }

    public T? GetSetting<T>(string key)
    {
        if (Settings.TryGetValue(key, out var value) && value is T typedValue)
            return typedValue;
        return default;
    }
}
