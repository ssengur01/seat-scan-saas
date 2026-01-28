using Microsoft.EntityFrameworkCore;
using SeatScan.Core.Entities;
using SeatScan.Core.Enums;
using SeatScan.Core.ValueObjects;
using SeatScan.Infrastructure.Data;
using SeatScan.Infrastructure.Repositories;
using SeatScan.Infrastructure.Services;

namespace SeatScan.Tests.Integration.Infrastructure;

public class RepositoryTests : IDisposable
{
    private readonly ApplicationDbContext _context;
    private readonly Repository<Tenant> _tenantRepository;
    private readonly Repository<User> _userRepository;

    public RepositoryTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        var tenantContext = new TenantContextService();
        _context = new ApplicationDbContext(options, tenantContext);
        _tenantRepository = new Repository<Tenant>(_context);
        _userRepository = new Repository<User>(_context);
    }

    [Fact]
    public async Task AddAsync_ShouldAddEntity()
    {
        var tenant = new Tenant
        {
            Id = Guid.NewGuid(),
            Name = "Test Tenant",
            Slug = TenantSlug.Create("test-tenant"),
            IsActive = true
        };

        await _tenantRepository.AddAsync(tenant);
        await _context.SaveChangesAsync();

        var retrieved = await _tenantRepository.GetByIdAsync(tenant.Id);

        Assert.NotNull(retrieved);
        Assert.Equal("Test Tenant", retrieved.Name);
        Assert.Equal("test-tenant", retrieved.Slug.Value);
    }

    [Fact]
    public async Task FindAsync_ShouldReturnMatchingEntities()
    {
        var tenant1 = new Tenant
        {
            Id = Guid.NewGuid(),
            Name = "Active Tenant",
            Slug = TenantSlug.Create("active-tenant"),
            IsActive = true
        };

        var tenant2 = new Tenant
        {
            Id = Guid.NewGuid(),
            Name = "Inactive Tenant",
            Slug = TenantSlug.Create("inactive-tenant"),
            IsActive = false
        };

        await _tenantRepository.AddAsync(tenant1);
        await _tenantRepository.AddAsync(tenant2);
        await _context.SaveChangesAsync();

        var activeTenants = await _tenantRepository.FindAsync(t => t.IsActive);

        Assert.Single(activeTenants);
        Assert.Equal("Active Tenant", activeTenants.First().Name);
    }

    [Fact]
    public async Task UpdateAsync_ShouldUpdateEntity()
    {
        var tenant = new Tenant
        {
            Id = Guid.NewGuid(),
            Name = "Original Name",
            Slug = TenantSlug.Create("original"),
            IsActive = true
        };

        await _tenantRepository.AddAsync(tenant);
        await _context.SaveChangesAsync();

        tenant.Name = "Updated Name";
        await _tenantRepository.UpdateAsync(tenant);
        await _context.SaveChangesAsync();

        var retrieved = await _tenantRepository.GetByIdAsync(tenant.Id);

        Assert.NotNull(retrieved);
        Assert.Equal("Updated Name", retrieved.Name);
    }

    [Fact]
    public async Task DeleteAsync_ShouldRemoveEntity()
    {
        var tenant = new Tenant
        {
            Id = Guid.NewGuid(),
            Name = "To Delete",
            Slug = TenantSlug.Create("to-delete"),
            IsActive = true
        };

        await _tenantRepository.AddAsync(tenant);
        await _context.SaveChangesAsync();

        await _tenantRepository.DeleteAsync(tenant);
        await _context.SaveChangesAsync();

        var retrieved = await _tenantRepository.GetByIdAsync(tenant.Id);

        Assert.Null(retrieved);
    }

    [Fact]
    public async Task AnyAsync_ShouldReturnTrueIfExists()
    {
        var tenant = new Tenant
        {
            Id = Guid.NewGuid(),
            Name = "Test",
            Slug = TenantSlug.Create("test"),
            IsActive = true
        };

        await _tenantRepository.AddAsync(tenant);
        await _context.SaveChangesAsync();

        var exists = await _tenantRepository.AnyAsync(t => t.Slug.Value == "test");

        Assert.True(exists);
    }

    [Fact]
    public async Task CountAsync_ShouldReturnCorrectCount()
    {
        var tenant1 = new Tenant
        {
            Id = Guid.NewGuid(),
            Name = "Tenant 1",
            Slug = TenantSlug.Create("tenant1"),
            IsActive = true
        };

        var tenant2 = new Tenant
        {
            Id = Guid.NewGuid(),
            Name = "Tenant 2",
            Slug = TenantSlug.Create("tenant2"),
            IsActive = true
        };

        await _tenantRepository.AddAsync(tenant1);
        await _tenantRepository.AddAsync(tenant2);
        await _context.SaveChangesAsync();

        var count = await _tenantRepository.CountAsync(t => t.IsActive);

        Assert.Equal(2, count);
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}
