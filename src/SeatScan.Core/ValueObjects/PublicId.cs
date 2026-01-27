namespace SeatScan.Core.ValueObjects;

public sealed class PublicId : IEquatable<PublicId>
{
    private const string AllowedChars = "abcdefghijklmnopqrstuvwxyz0123456789";
    private const int DefaultLength = 12;

    public string Value { get; private set; }

    private PublicId(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("PublicId cannot be null or empty.", nameof(value));

        if (!IsValid(value))
            throw new ArgumentException($"PublicId '{value}' contains invalid characters. Only lowercase letters and numbers are allowed.", nameof(value));

        Value = value;
    }

    public static PublicId Create(string value) => new(value);

    public static PublicId Generate()
    {
        var random = new Random();
        var chars = new char[DefaultLength];
        for (int i = 0; i < DefaultLength; i++)
        {
            chars[i] = AllowedChars[random.Next(AllowedChars.Length)];
        }
        return new PublicId(new string(chars));
    }

    private static bool IsValid(string value)
    {
        return !string.IsNullOrWhiteSpace(value) && value.All(c => AllowedChars.Contains(c));
    }

    public bool Equals(PublicId? other)
    {
        if (other is null) return false;
        return Value == other.Value;
    }

    public override bool Equals(object? obj) => obj is PublicId other && Equals(other);
    public override int GetHashCode() => Value.GetHashCode();
    public override string ToString() => Value;

    public static implicit operator string(PublicId publicId) => publicId.Value;
    public static explicit operator PublicId(string value) => new(value);
}
