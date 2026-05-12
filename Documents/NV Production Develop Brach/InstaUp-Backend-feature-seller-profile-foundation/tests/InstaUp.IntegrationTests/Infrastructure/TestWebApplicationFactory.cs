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

namespace InstaUp.IntegrationTests.Infrastructure;

// Non-generic wrapper class to avoid generic type issues in tests
public sealed class TestWebApplicationFactory : CustomWebApplicationFactory<Program>
{
    // Expose MockMailService from base class
    public new Mock<IMailService> MockMailService { get; } = new();
    
    // Expose TimeProvider and Cache properties for tests that need them
    public TestTimeProvider TimeProvider => GetTimeProvider();
    public FakeDistributedCache Cache => GetCache();
    
    private TestTimeProvider GetTimeProvider()
    {
        // Access to TimeProvider from base class via reflection or service locator
        using var scope = Services.CreateScope();
        return scope.ServiceProvider.GetRequiredService<TestTimeProvider>();
    }
    
    private FakeDistributedCache GetCache()
    {
        // Access to Cache from base class via reflection or service locator
        using var scope = Services.CreateScope();
        return scope.ServiceProvider.GetRequiredService<FakeDistributedCache>();
    }
}
