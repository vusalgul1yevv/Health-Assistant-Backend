using InstaUp.Domain.Entities.Comunity;
using InstaUp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace InstaUp.Infrastructure.Persistence;

public class InstaUpDbContext : DbContext
{
    public InstaUpDbContext(DbContextOptions<InstaUpDbContext> options) : base(options)
    {
    }

    public DbSet<Seller> Sellers { get; set; } = null!;
    public DbSet<County> Counties { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var entries = ChangeTracker.Entries<BaseEntity>();

        foreach (var entry in entries)
        {
            _ = entry.State switch
            {
                EntityState.Added => entry.Entity.CreatedAt = DateTime.Now,
                EntityState.Modified => entry.Entity.UpdatedAt = DateTime.Now,
                _ => DateTime.UtcNow
            };
        }

        return await base.SaveChangesAsync(cancellationToken);
    }
}
