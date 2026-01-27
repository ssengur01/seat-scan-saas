using SeatScan.Core.ValueObjects;

namespace SeatScan.Tests.Unit.ValueObjects;

public class NormalizedCoordinatesTests
{
    [Fact]
    public void Create_WithValidCoordinates_ShouldSucceed()
    {
        var coords = NormalizedCoordinates.Create(0.1, 0.2, 0.3, 0.4);

        Assert.NotNull(coords);
        Assert.Equal(0.1, coords.X);
        Assert.Equal(0.2, coords.Y);
        Assert.Equal(0.3, coords.Width);
        Assert.Equal(0.4, coords.Height);
    }

    [Fact]
    public void Create_WithNegativeValues_ShouldThrowException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            NormalizedCoordinates.Create(-0.1, 0.2, 0.3, 0.4));
    }

    [Fact]
    public void Create_WithValuesAboveOne_ShouldThrowException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            NormalizedCoordinates.Create(1.1, 0.2, 0.3, 0.4));
    }

    [Fact]
    public void Create_WithXPlusWidthExceedingOne_ShouldThrowException()
    {
        Assert.Throws<ArgumentException>(() =>
            NormalizedCoordinates.Create(0.6, 0.2, 0.5, 0.3));
    }

    [Fact]
    public void Create_WithYPlusHeightExceedingOne_ShouldThrowException()
    {
        Assert.Throws<ArgumentException>(() =>
            NormalizedCoordinates.Create(0.1, 0.6, 0.3, 0.5));
    }

    [Fact]
    public void Create_WithBoundaryValues_ShouldSucceed()
    {
        var coords = NormalizedCoordinates.Create(0.0, 0.0, 1.0, 1.0);

        Assert.NotNull(coords);
    }

    [Fact]
    public void Equals_WithSameValues_ShouldReturnTrue()
    {
        var coords1 = NormalizedCoordinates.Create(0.1, 0.2, 0.3, 0.4);
        var coords2 = NormalizedCoordinates.Create(0.1, 0.2, 0.3, 0.4);

        Assert.True(coords1.Equals(coords2));
        Assert.Equal(coords1.GetHashCode(), coords2.GetHashCode());
    }
}
