namespace SeatScan.Core.Contexts;

public class DomainContext
{
    public string EntityType { get; set; } = string.Empty;
    public Guid? EntityId { get; set; }
    public Dictionary<string, object> Metadata { get; set; } = new();

    public static DomainContext Create(string entityType, Guid? entityId = null)
    {
        return new DomainContext
        {
            EntityType = entityType,
            EntityId = entityId
        };
    }

    public DomainContext WithMetadata(string key, object value)
    {
        Metadata[key] = value;
        return this;
    }

    public T? GetMetadata<T>(string key)
    {
        if (Metadata.TryGetValue(key, out var value) && value is T typedValue)
            return typedValue;
        return default;
    }
}
