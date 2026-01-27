using SeatScan.Core.ValueObjects;

namespace SeatScan.Tests.Unit.ValueObjects;

public class PublicIdTests
{
    [Fact]
    public void Create_WithValidValue_ShouldSucceed()
    {
        var validId = "abc123xyz";
        var publicId = PublicId.Create(validId);

        Assert.NotNull(publicId);
        Assert.Equal(validId, publicId.Value);
    }

    [Fact]
    public void Create_WithInvalidCharacters_ShouldThrowException()
    {
        var invalidId = "ABC123XYZ";

        Assert.Throws<ArgumentException>(() => PublicId.Create(invalidId));
    }

    [Fact]
    public void Create_WithSpecialCharacters_ShouldThrowException()
    {
        var invalidId = "abc-123_xyz";

        Assert.Throws<ArgumentException>(() => PublicId.Create(invalidId));
    }

    [Fact]
    public void Create_WithNullOrEmpty_ShouldThrowException()
    {
        Assert.Throws<ArgumentException>(() => PublicId.Create(string.Empty));
        Assert.Throws<ArgumentException>(() => PublicId.Create(null!));
    }

    [Fact]
    public void Generate_ShouldCreateValidPublicId()
    {
        var publicId = PublicId.Generate();
        const string allowedChars = "abcdefghijklmnopqrstuvwxyz0123456789";

        Assert.NotNull(publicId);
        Assert.Equal(12, publicId.Value.Length);
        Assert.All(publicId.Value, c => Assert.True(allowedChars.Contains(c)));
    }

    [Fact]
    public void Equals_WithSameValue_ShouldReturnTrue()
    {
        var id1 = PublicId.Create("test123");
        var id2 = PublicId.Create("test123");

        Assert.True(id1.Equals(id2));
        Assert.Equal(id1.GetHashCode(), id2.GetHashCode());
    }

    [Fact]
    public void Equals_WithDifferentValue_ShouldReturnFalse()
    {
        var id1 = PublicId.Create("test123");
        var id2 = PublicId.Create("test456");

        Assert.False(id1.Equals(id2));
    }
}
