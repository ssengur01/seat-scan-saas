using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using SeatScan.Core.Common;
using SeatScan.Core.DTOs;
using SeatScan.Core.Enums;
using SeatScan.Core.Entities;
using SeatScan.Core.ValueObjects;
using SeatScan.Infrastructure.Data;
using SeatScan.Infrastructure.Services;

namespace SeatScan.Tests.Integration.Services;

public class AuthServiceTests : IDisposable
{
    private readonly ApplicationDbContext _context;
    private readonly AuthService _authService;
    private readonly PasswordHasher _passwordHasher;

    public AuthServiceTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        var tenantContext = new TenantContextService();
        _context = new ApplicationDbContext(options, tenantContext);

        _passwordHasher = new PasswordHasher();

        var jwtSettings = Options.Create(new JwtSettings
        {
            Secret = "test-secret-key-with-at-least-32-characters-long",
            Issuer = "test-issuer",
            Audience = "test-audience",
            ExpirationMinutes = 60
        });

        var jwtTokenService = new JwtTokenService(jwtSettings);
        _authService = new AuthService(_context, _passwordHasher, jwtTokenService);
    }

    [Fact]
    public async Task RegisterAsync_WithValidData_ShouldCreateUserAndTenant()
    {
        var request = new RegisterRequest
        {
            Email = "test@example.com",
            Password = "password123",
            FirstName = "John",
            LastName = "Doe",
            TenantName = "Test Company"
        };

        var result = await _authService.RegisterAsync(request);

        Assert.NotNull(result);
        Assert.Equal("test@example.com", result.Email);
        Assert.Equal("John Doe", result.FullName);
        Assert.Equal("TenantAdmin", result.Role);
        Assert.NotEmpty(result.Token);

        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == request.Email);
        Assert.NotNull(user);
        Assert.True(_passwordHasher.VerifyPassword(request.Password, user.PasswordHash));

        var tenant = await _context.Tenants.FirstOrDefaultAsync(t => t.Id == user.TenantId);
        Assert.NotNull(tenant);
        Assert.Equal("Test Company", tenant.Name);
    }

    [Fact]
    public async Task RegisterAsync_WithExistingEmail_ShouldReturnNull()
    {
        var existingTenant = new Tenant
        {
            Id = Guid.NewGuid(),
            Name = "Existing",
            Slug = TenantSlug.Create("existing"),
            IsActive = true
        };

        var existingUser = new User
        {
            Id = Guid.NewGuid(),
            TenantId = existingTenant.Id,
            Email = "existing@example.com",
            PasswordHash = _passwordHasher.HashPassword("password"),
            FirstName = "Existing",
            LastName = "User",
            Role = UserRole.TenantAdmin,
            IsActive = true
        };

        _context.Tenants.Add(existingTenant);
        _context.Users.Add(existingUser);
        await _context.SaveChangesAsync();

        var request = new RegisterRequest
        {
            Email = "existing@example.com",
            Password = "newpassword",
            FirstName = "New",
            LastName = "User",
            TenantName = "New Company"
        };

        var result = await _authService.RegisterAsync(request);

        Assert.Null(result);
    }

    [Fact]
    public async Task LoginAsync_WithValidCredentials_ShouldReturnToken()
    {
        var tenant = new Tenant
        {
            Id = Guid.NewGuid(),
            Name = "Test Company",
            Slug = TenantSlug.Create("test-company"),
            IsActive = true
        };

        var user = new User
        {
            Id = Guid.NewGuid(),
            TenantId = tenant.Id,
            Email = "user@example.com",
            PasswordHash = _passwordHasher.HashPassword("password123"),
            FirstName = "Test",
            LastName = "User",
            Role = UserRole.TenantUser,
            IsActive = true
        };

        _context.Tenants.Add(tenant);
        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        var request = new LoginRequest
        {
            Email = "user@example.com",
            Password = "password123"
        };

        var result = await _authService.LoginAsync(request);

        Assert.NotNull(result);
        Assert.Equal("user@example.com", result.Email);
        Assert.Equal("Test User", result.FullName);
        Assert.NotEmpty(result.Token);
    }

    [Fact]
    public async Task LoginAsync_WithInvalidEmail_ShouldReturnNull()
    {
        var request = new LoginRequest
        {
            Email = "nonexistent@example.com",
            Password = "password123"
        };

        var result = await _authService.LoginAsync(request);

        Assert.Null(result);
    }

    [Fact]
    public async Task LoginAsync_WithInvalidPassword_ShouldReturnNull()
    {
        var tenant = new Tenant
        {
            Id = Guid.NewGuid(),
            Name = "Test Company",
            Slug = TenantSlug.Create("test-company"),
            IsActive = true
        };

        var user = new User
        {
            Id = Guid.NewGuid(),
            TenantId = tenant.Id,
            Email = "user@example.com",
            PasswordHash = _passwordHasher.HashPassword("correctpassword"),
            FirstName = "Test",
            LastName = "User",
            Role = UserRole.TenantUser,
            IsActive = true
        };

        _context.Tenants.Add(tenant);
        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        var request = new LoginRequest
        {
            Email = "user@example.com",
            Password = "wrongpassword"
        };

        var result = await _authService.LoginAsync(request);

        Assert.Null(result);
    }

    [Fact]
    public async Task LoginAsync_WithInactiveUser_ShouldReturnNull()
    {
        var tenant = new Tenant
        {
            Id = Guid.NewGuid(),
            Name = "Test Company",
            Slug = TenantSlug.Create("test-company"),
            IsActive = true
        };

        var user = new User
        {
            Id = Guid.NewGuid(),
            TenantId = tenant.Id,
            Email = "inactive@example.com",
            PasswordHash = _passwordHasher.HashPassword("password123"),
            FirstName = "Inactive",
            LastName = "User",
            Role = UserRole.TenantUser,
            IsActive = false
        };

        _context.Tenants.Add(tenant);
        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        var request = new LoginRequest
        {
            Email = "inactive@example.com",
            Password = "password123"
        };

        var result = await _authService.LoginAsync(request);

        Assert.Null(result);
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}
