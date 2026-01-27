using SeatScan.Core.ValueObjects;

namespace SeatScan.Tests.Unit.ValueObjects;

public class TenantSlugTests
{
    [Fact]
    public void Create_WithValidSlug_ShouldSucceed()
    {
        var slug = TenantSlug.Create("my-company");

        Assert.NotNull(slug);
        Assert.Equal("my-company", slug.Value);
    }

    [Fact]
    public void Create_WithInvalidCharacters_ShouldThrowException()
    {
        Assert.Throws<ArgumentException>(() => TenantSlug.Create("My_Company"));
    }

    [Fact]
    public void Create_WithTooShort_ShouldThrowException()
    {
        Assert.Throws<ArgumentException>(() => TenantSlug.Create("ab"));
    }

    [Fact]
    public void Create_WithTooLong_ShouldThrowException()
    {
        var longSlug = new string('a', 51);
        Assert.Throws<ArgumentException>(() => TenantSlug.Create(longSlug));
    }

    [Fact]
    public void Create_WithHyphenAtStart_ShouldThrowException()
    {
        Assert.Throws<ArgumentException>(() => TenantSlug.Create("-company"));
    }

    [Fact]
    public void Create_WithHyphenAtEnd_ShouldThrowException()
    {
        Assert.Throws<ArgumentException>(() => TenantSlug.Create("company-"));
    }

    [Fact]
    public void FromName_WithSpaces_ShouldConvertToHyphens()
    {
        var slug = TenantSlug.FromName("My Great Company");

        Assert.Equal("my-great-company", slug.Value);
    }

    [Fact]
    public void FromName_WithUnderscores_ShouldConvertToHyphens()
    {
        var slug = TenantSlug.FromName("my_company_name");

        Assert.Equal("my-company-name", slug.Value);
    }

    [Fact]
    public void FromName_WithSpecialCharacters_ShouldRemoveThem()
    {
        var slug = TenantSlug.FromName("My Company! @#$%");

        Assert.Equal("my-company", slug.Value);
    }

    [Fact]
    public void FromName_WithMultipleSpaces_ShouldConvertToSingleHyphen()
    {
        var slug = TenantSlug.FromName("My    Company");

        Assert.Equal("my-company", slug.Value);
    }

    [Fact]
    public void Equals_WithSameValue_ShouldReturnTrue()
    {
        var slug1 = TenantSlug.Create("company");
        var slug2 = TenantSlug.Create("company");

        Assert.True(slug1.Equals(slug2));
        Assert.Equal(slug1.GetHashCode(), slug2.GetHashCode());
    }
}
