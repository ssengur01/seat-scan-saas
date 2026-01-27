namespace SeatScan.Core.ValueObjects;

public sealed class TenantSlug : IEquatable<TenantSlug>
{
    private const string AllowedChars = "abcdefghijklmnopqrstuvwxyz0123456789-";

    public string Value { get; private set; }

    private TenantSlug(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("TenantSlug cannot be null or empty.", nameof(value));

        if (value.Length < 3 || value.Length > 50)
            throw new ArgumentException("TenantSlug must be between 3 and 50 characters.", nameof(value));

        if (!IsValid(value))
            throw new ArgumentException($"TenantSlug '{value}' contains invalid characters. Only lowercase letters, numbers, and hyphens are allowed.", nameof(value));

        if (value.StartsWith('-') || value.EndsWith('-'))
            throw new ArgumentException("TenantSlug cannot start or end with a hyphen.", nameof(value));

        Value = value;
    }

    public static TenantSlug Create(string value) => new(value);

    public static TenantSlug FromName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name cannot be null or empty.", nameof(name));

        var slug = name.ToLowerInvariant()
            .Replace(" ", "-")
            .Replace("_", "-");

        slug = new string(slug.Where(c => AllowedChars.Contains(c)).ToArray());

        while (slug.Contains("--"))
            slug = slug.Replace("--", "-");

        slug = slug.Trim('-');

        return new TenantSlug(slug);
    }

    private static bool IsValid(string value)
    {
        return !string.IsNullOrWhiteSpace(value) && value.All(c => AllowedChars.Contains(c));
    }

    public bool Equals(TenantSlug? other)
    {
        if (other is null) return false;
        return Value == other.Value;
    }

    public override bool Equals(object? obj) => obj is TenantSlug other && Equals(other);
    public override int GetHashCode() => Value.GetHashCode();
    public override string ToString() => Value;

    public static implicit operator string(TenantSlug slug) => slug.Value;
    public static explicit operator TenantSlug(string value) => new(value);
}
