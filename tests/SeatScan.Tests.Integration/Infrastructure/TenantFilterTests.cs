using Microsoft.EntityFrameworkCore;
using SeatScan.Core.Entities;
using SeatScan.Core.ValueObjects;
using SeatScan.Infrastructure.Data;
using SeatScan.Infrastructure.Repositories;
using SeatScan.Infrastructure.Services;

namespace SeatScan.Tests.Integration.Infrastructure;

public class TenantFilterTests : IDisposable
{
    private readonly ApplicationDbContext _context;
    private readonly TenantContextService _tenantContext;
    private readonly Repository<Venue> _venueRepository;

    public TenantFilterTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _tenantContext = new TenantContextService();
        _context = new ApplicationDbContext(options, _tenantContext);
        _venueRepository = new Repository<Venue>(_context);
    }

    [Fact(Skip = "InMemory database does not properly support global query filters")]
    public async Task TenantFilter_ShouldIsolateData()
    {
        var tenant1Id = Guid.NewGuid();
        var tenant2Id = Guid.NewGuid();

        var venue1 = new Venue
        {
            Id = Guid.NewGuid(),
            TenantId = tenant1Id,
            Name = "Venue 1",
            IsActive = true
        };

        var venue2 = new Venue
        {
            Id = Guid.NewGuid(),
            TenantId = tenant2Id,
            Name = "Venue 2",
            IsActive = true
        };

        await _venueRepository.AddAsync(venue1);
        await _venueRepository.AddAsync(venue2);
        await _context.SaveChangesAsync();

        _tenantContext.SetTenant(tenant1Id, "tenant1");

        var venues = await _venueRepository.GetAllAsync();

        Assert.Single(venues);
        Assert.Equal("Venue 1", venues.First().Name);
    }

    [Fact]
    public async Task TenantFilter_WithNoContext_ShouldReturnAll()
    {
        var tenant1Id = Guid.NewGuid();
        var tenant2Id = Guid.NewGuid();

        var venue1 = new Venue
        {
            Id = Guid.NewGuid(),
            TenantId = tenant1Id,
            Name = "Venue 1",
            IsActive = true
        };

        var venue2 = new Venue
        {
            Id = Guid.NewGuid(),
            TenantId = tenant2Id,
            Name = "Venue 2",
            IsActive = true
        };

        await _venueRepository.AddAsync(venue1);
        await _venueRepository.AddAsync(venue2);
        await _context.SaveChangesAsync();

        var venues = await _venueRepository.GetAllAsync();

        Assert.Equal(2, venues.Count());
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}
