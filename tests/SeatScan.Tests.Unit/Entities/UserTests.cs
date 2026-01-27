using SeatScan.Core.Entities;
using SeatScan.Core.Enums;

namespace SeatScan.Tests.Unit.Entities;

public class UserTests
{
    [Fact]
    public void User_FullName_ShouldCombineFirstAndLastName()
    {
        var user = new User
        {
            FirstName = "John",
            LastName = "Doe"
        };

        Assert.Equal("John Doe", user.FullName);
    }

    [Fact]
    public void User_FullName_WithOnlyFirstName_ShouldReturnTrimmed()
    {
        var user = new User
        {
            FirstName = "John",
            LastName = ""
        };

        Assert.Equal("John", user.FullName);
    }

    [Fact]
    public void User_DefaultState_ShouldBeActiveWithTenantUserRole()
    {
        var user = new User();

        Assert.True(user.IsActive);
        Assert.Equal(UserRole.TenantUser, user.Role);
    }
}
