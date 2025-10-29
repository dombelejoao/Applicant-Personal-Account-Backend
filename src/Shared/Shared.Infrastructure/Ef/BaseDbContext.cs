
using Microsoft.EntityFrameworkCore;

namespace Shared.Infrastructure.Ef;

public abstract class BaseDbContext : DbContext
{
    protected BaseDbContext(DbContextOptions options) : base(options) { }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var entries = ChangeTracker.Entries().Where(e => e.State is EntityState.Added or EntityState.Modified);
        var now = DateTimeOffset.UtcNow;
        foreach (var e in entries)
        {
            if (e.CurrentValues.Properties.Any(p => p.Name == "UpdatedAt"))
                e.CurrentValues["UpdatedAt"] = now;
            if (e.State == EntityState.Added && e.CurrentValues.Properties.Any(p => p.Name == "CreatedAt"))
                e.CurrentValues["CreatedAt"] = now;
        }
        return base.SaveChangesAsync(cancellationToken);
    }
}

