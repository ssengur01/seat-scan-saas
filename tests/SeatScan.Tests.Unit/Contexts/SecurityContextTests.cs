using SeatScan.Core.Contexts;
using SeatScan.Core.Enums;

namespace SeatScan.Tests.Unit.Contexts;

public class SecurityContextTests
{
    [Fact]
    public void Anonymous_ShouldCreateUnauthenticatedContext()
    {
        var context = SecurityContext.Anonymous();

        Assert.False(context.IsAuthenticated);
        Assert.Equal(UserRole.Public, context.Role);
        Assert.Null(context.UserId);
    }

    [Fact]
    public void Authenticated_ShouldCreateAuthenticatedContext()
    {
        var userId = Guid.NewGuid();
        var tenantId = Guid.NewGuid();
        var context = SecurityContext.Authenticated(userId, "test@test.com", UserRole.TenantAdmin, tenantId);

        Assert.True(context.IsAuthenticated);
        Assert.Equal(userId, context.UserId);
        Assert.Equal("test@test.com", context.Email);
        Assert.Equal(UserRole.TenantAdmin, context.Role);
        Assert.Equal(tenantId, context.TenantId);
    }

    [Fact]
    public void HasPermission_WithExistingPermission_ShouldReturnTrue()
    {
        var context = SecurityContext.Anonymous().WithPermissions("read:seats", "write:seats");

        Assert.True(context.HasPermission("read:seats"));
        Assert.True(context.HasPermission("write:seats"));
        Assert.False(context.HasPermission("delete:seats"));
    }

    [Fact]
    public void HasRole_WithMatchingRole_ShouldReturnTrue()
    {
        var context = SecurityContext.Authenticated(Guid.NewGuid(), "test@test.com", UserRole.TenantAdmin, Guid.NewGuid());

        Assert.True(context.HasRole(UserRole.TenantAdmin));
        Assert.False(context.HasRole(UserRole.SuperAdmin));
    }

    [Fact]
    public void HasRoleOrHigher_ShouldCheckRoleHierarchy()
    {
        var superAdminContext = SecurityContext.Authenticated(Guid.NewGuid(), "admin@test.com", UserRole.SuperAdmin, Guid.NewGuid());
        var tenantAdminContext = SecurityContext.Authenticated(Guid.NewGuid(), "tenant@test.com", UserRole.TenantAdmin, Guid.NewGuid());
        var userContext = SecurityContext.Authenticated(Guid.NewGuid(), "user@test.com", UserRole.TenantUser, Guid.NewGuid());

        Assert.True(superAdminContext.HasRoleOrHigher(UserRole.TenantAdmin));
        Assert.True(superAdminContext.HasRoleOrHigher(UserRole.TenantUser));

        Assert.True(tenantAdminContext.HasRoleOrHigher(UserRole.TenantUser));
        Assert.False(tenantAdminContext.HasRoleOrHigher(UserRole.SuperAdmin));

        Assert.False(userContext.HasRoleOrHigher(UserRole.TenantAdmin));
    }
}
