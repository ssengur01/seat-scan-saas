namespace SeatScan.Core.ValueObjects;

public sealed class NormalizedCoordinates : IEquatable<NormalizedCoordinates>
{
    public double X { get; private set; }
    public double Y { get; private set; }
    public double Width { get; private set; }
    public double Height { get; private set; }

    private NormalizedCoordinates(double x, double y, double width, double height)
    {
        ValidateRange(x, nameof(x));
        ValidateRange(y, nameof(y));
        ValidateRange(width, nameof(width));
        ValidateRange(height, nameof(height));

        if (x + width > 1.0)
            throw new ArgumentException("X + Width cannot exceed 1.0");

        if (y + height > 1.0)
            throw new ArgumentException("Y + Height cannot exceed 1.0");

        X = x;
        Y = y;
        Width = width;
        Height = height;
    }

    public static NormalizedCoordinates Create(double x, double y, double width, double height)
        => new(x, y, width, height);

    private static void ValidateRange(double value, string paramName)
    {
        if (value < 0.0 || value > 1.0)
            throw new ArgumentOutOfRangeException(paramName, $"{paramName} must be between 0 and 1.");
    }

    public bool Equals(NormalizedCoordinates? other)
    {
        if (other is null) return false;
        return X == other.X && Y == other.Y && Width == other.Width && Height == other.Height;
    }

    public override bool Equals(object? obj) => obj is NormalizedCoordinates other && Equals(other);
    public override int GetHashCode() => HashCode.Combine(X, Y, Width, Height);
    public override string ToString() => $"X={X:F3}, Y={Y:F3}, W={Width:F3}, H={Height:F3}";
}
