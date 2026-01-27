using SeatScan.Core.Entities;
using SeatScan.Core.ValueObjects;

namespace SeatScan.Tests.Unit.Entities;

public class TenantTests
{
    [Fact]
    public void Tenant_DefaultState_ShouldBeActive()
    {
        var tenant = new Tenant
        {
            Name = "Test Company",
            Slug = TenantSlug.Create("test-company")
        };

        Assert.True(tenant.IsActive);
        Assert.Empty(tenant.Users);
        Assert.Empty(tenant.Venues);
    }

    [Fact]
    public void Tenant_WithContactInfo_ShouldStoreCorrectly()
    {
        var tenant = new Tenant
        {
            Name = "Test Company",
            Slug = TenantSlug.Create("test-company"),
            ContactEmail = "contact@test.com",
            ContactPhone = "+1234567890",
            Address = "123 Main St"
        };

        Assert.Equal("contact@test.com", tenant.ContactEmail);
        Assert.Equal("+1234567890", tenant.ContactPhone);
        Assert.Equal("123 Main St", tenant.Address);
    }
}
