using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using SeatScan.Core.Interfaces;

namespace SeatScan.Infrastructure.Data;

public class ApplicationDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
{
    public ApplicationDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
        optionsBuilder.UseSqlServer("Server=localhost,1433;Database=SeatScanDb;User Id=sa;Password=YourStrong!Passw0rd;TrustServerCertificate=True;");

        var tenantContext = new DesignTimeTenantContext();

        return new ApplicationDbContext(optionsBuilder.Options, tenantContext);
    }

    private class DesignTimeTenantContext : ITenantContext
    {
        public Guid? TenantId => null;
        public string? TenantSlug => null;
        public bool IsAuthenticated => false;

        public void SetTenant(Guid tenantId, string tenantSlug) { }
        public void Clear() { }
    }
}
