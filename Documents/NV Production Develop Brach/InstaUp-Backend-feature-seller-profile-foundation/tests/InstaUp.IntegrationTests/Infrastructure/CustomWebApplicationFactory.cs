using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using InstaUp.Infrastructure.Persistence;
using InstaUp.Application.Services;
using InstaUp.Domain.Entities.Identity;
using InstaUp.Domain.Entities.Enum;
using Moq;
using Microsoft.Data.Sqlite;
using System.Data.Common;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace InstaUp.IntegrationTests.Infrastructure
{
    public class CustomWebApplicationFactory<TProgram> : WebApplicationFactory<TProgram> where TProgram : class
    {
        public Mock<IMailService> MockMailService { get; } = new();

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Test");

            builder.ConfigureServices(services =>
            {
                // Remove real DbContext
                var descriptor = services.SingleOrDefault(d => d.ServiceType == typeof(DbContextOptions<InstaUpDbContext>));
                if (descriptor != null) services.Remove(descriptor);

                // Add SQLite in-memory
                services.AddSingleton<DbConnection>(container =>
                {
                    var connection = new SqliteConnection("DataSource=:memory:");
                    connection.Open();
                    return connection;
                });

                services.AddDbContext<InstaUpDbContext>((container, options) =>
                {
                    var connection = container.GetRequiredService<DbConnection>();
                    options.UseSqlite(connection);
                    options.ConfigureWarnings(warnings => warnings.Ignore(RelationalEventId.PendingModelChangesWarning));
                });

                // Remove real Redis
                var redisDescriptor = services.SingleOrDefault(d => d.ServiceType == typeof(IDistributedCache));
                if (redisDescriptor != null) services.Remove(redisDescriptor);

                // Add In-Memory Cache as IDistributedCache
                services.AddDistributedMemoryCache();

                // Mock Mail Service
                var mailDescriptor = services.SingleOrDefault(d => d.ServiceType == typeof(IMailService));
                if (mailDescriptor != null) services.Remove(mailDescriptor);
                services.AddSingleton(MockMailService.Object);

                // Apply migrations to create proper schema
                var sp = services.BuildServiceProvider();
                using var scope = sp.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<InstaUpDbContext>();
                db.Database.Migrate();
                
                // Create default data if needed
                db.Database.ExecuteSqlRaw(@"
                    -- Create default Seller role
                    INSERT OR IGNORE INTO ""AspNetRoles"" (""Id"", ""Name"", ""NormalizedName"", ""ConcurrencyStamp"") 
                    VALUES ('seller-role-id', 'Seller', 'SELLER', '00000000-0000-0000-0000-000000000000');
                ");
            });
        }
    }
}
