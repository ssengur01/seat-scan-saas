using Microsoft.EntityFrameworkCore;
using SeatScan.Core.Entities;
using SeatScan.Core.ValueObjects;
using SeatScan.Infrastructure.Data;
using SeatScan.Infrastructure.Repositories;
using SeatScan.Infrastructure.Services;

namespace SeatScan.Tests.Integration.Infrastructure;

public class UnitOfWorkTests : IDisposable
{
    private readonly ApplicationDbContext _context;
    private readonly UnitOfWork _unitOfWork;

    public UnitOfWorkTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        var tenantContext = new TenantContextService();
        _context = new ApplicationDbContext(options, tenantContext);
        _unitOfWork = new UnitOfWork(_context);
    }

    [Fact]
    public async Task Repository_ShouldReturnSameInstanceForSameType()
    {
        var repo1 = _unitOfWork.Repository<Tenant>();
        var repo2 = _unitOfWork.Repository<Tenant>();

        Assert.Same(repo1, repo2);
    }

    [Fact]
    public async Task SaveChangesAsync_ShouldPersistChanges()
    {
        var tenantRepo = _unitOfWork.Repository<Tenant>();

        var tenant = new Tenant
        {
            Id = Guid.NewGuid(),
            Name = "Test Tenant",
            Slug = TenantSlug.Create("test-tenant"),
            IsActive = true
        };

        await tenantRepo.AddAsync(tenant);
        var result = await _unitOfWork.SaveChangesAsync();

        Assert.True(result > 0);

        var retrieved = await tenantRepo.GetByIdAsync(tenant.Id);
        Assert.NotNull(retrieved);
    }

    [Fact(Skip = "InMemory database does not support transactions")]
    public async Task Transaction_ShouldCommitSuccessfully()
    {
        var tenantRepo = _unitOfWork.Repository<Tenant>();

        await _unitOfWork.BeginTransactionAsync();

        var tenant = new Tenant
        {
            Id = Guid.NewGuid(),
            Name = "Transaction Test",
            Slug = TenantSlug.Create("transaction-test"),
            IsActive = true
        };

        await tenantRepo.AddAsync(tenant);
        await _unitOfWork.SaveChangesAsync();
        await _unitOfWork.CommitTransactionAsync();

        var retrieved = await tenantRepo.GetByIdAsync(tenant.Id);
        Assert.NotNull(retrieved);
    }

    [Fact(Skip = "InMemory database does not support transactions")]
    public async Task Transaction_ShouldRollbackOnFailure()
    {
        var tenantRepo = _unitOfWork.Repository<Tenant>();

        await _unitOfWork.BeginTransactionAsync();

        var tenant = new Tenant
        {
            Id = Guid.NewGuid(),
            Name = "Rollback Test",
            Slug = TenantSlug.Create("rollback-test"),
            IsActive = true
        };

        await tenantRepo.AddAsync(tenant);
        await _unitOfWork.SaveChangesAsync();
        await _unitOfWork.RollbackTransactionAsync();

        var retrieved = await tenantRepo.GetByIdAsync(tenant.Id);
        Assert.Null(retrieved);
    }

    public void Dispose()
    {
        _unitOfWork.Dispose();
        _context.Dispose();
    }
}
