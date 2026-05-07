namespace InstaUp.Infrastructure.Persistence;


public class InstaUpDbContext(DbContextOptions<InstaUpDbContext> options) : IdentityDbContext<AppUser, AppRole, string>(options)
{


    public DbSet<County> Counties { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

    }


    protected async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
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
