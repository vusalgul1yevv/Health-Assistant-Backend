

using InstaUp.Infrastructure;
using Microsoft.EntityFrameworkCore.Design;

namespace InstaUp.Infrastructure
{
    public sealed class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<InstaUpDbContext>
    {
        public InstaUpDbContext CreateDbContext(string[] args)
        {
            DbContextOptionsBuilder<InstaUpDbContext> optionsBuilder = new DbContextOptionsBuilder<InstaUpDbContext>();
            optionsBuilder.UseNpgsql(Configuration.ConnectionString);
            return new InstaUpDbContext(optionsBuilder.Options);
        }
    }
}
