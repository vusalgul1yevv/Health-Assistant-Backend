using InstaUp.Application.Services;
using InstaUp.Contracts.Dto.Authorize;
using InstaUp.Domain.Entities;
using InstaUp.IntegrationTests.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using System.Net.Http.Json;
using Moq;

namespace InstaUp.IntegrationTests;

public sealed class InstagramAuthIntegrationTests
{
    [Fact]
    public async Task Instagram_connect_start_creates_state_and_one_time_code()
    {
        await using var factory = new TestWebApplicationFactory();
        var scope = factory.Services.CreateScope();
        var userManager = scope.ServiceProvider.GetRequiredService<Microsoft.AspNetCore.Identity.UserManager<InstaUp.Domain.Entities.Identity.AppUser>>();
        
        // Create test user
        var user = new InstaUp.Domain.Entities.Identity.AppUser
        {
            UserName = "test@example.com",
            Email = "test@example.com",
            FirstName = "Test",
            LastName = "User"
        };
        await userManager.CreateAsync(user, "Password123!");
        await userManager.AddToRoleAsync(user, "Seller");

        // Get JWT token
        var tokenService = scope.ServiceProvider.GetRequiredService<InstaUp.Application.Services.ITokenServices>();
        var token = tokenService.CreateAccessToken(900, user, ["Seller"]);

        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token.AccessToken);

        var response = await client.PostAsJsonAsync("/api/auth/instagram/connect/start", 
            new InstagramConnectRequest(InstagramPermission.DmPermissions));
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<InstagramConnectRedirectResponse>();
        
        Assert.NotNull(result);
        Assert.NotNull(result.RedirectUrl);
        Assert.NotNull(result.State);
        Assert.NotNull(result.OneTimeCode);
        Assert.Contains("api.instagram.com/oauth/authorize", result.RedirectUrl);
        Assert.Contains("instagram_basic", result.RedirectUrl);
        Assert.Contains("instagram_manage_messages", result.RedirectUrl);
    }

    [Fact]
    public async Task Instagram_connect_callback_missing_state_fails()
    {
        await using var factory = new TestWebApplicationFactory();
        var client = factory.CreateClient();

        var response = await client.GetAsync("/api/auth/instagram/connect/callback?code=valid_code");
        Assert.Equal(System.Net.HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Instagram_connect_callback_invalid_state_fails()
    {
        await using var factory = new TestWebApplicationFactory();
        var client = factory.CreateClient();

        var response = await client.GetAsync("/api/auth/instagram/connect/callback?code=valid_code&state=invalid_state");
        Assert.Equal(System.Net.HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Instagram_connect_callback_provider_error_safe_handled()
    {
        await using var factory = new TestWebApplicationFactory();
        var client = factory.CreateClient();

        var response = await client.GetAsync("/api/auth/instagram/connect/callback?error=access_denied&error_description=User denied access");
        Assert.Equal(System.Net.HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Instagram_connect_start_requires_auth()
    {
        await using var factory = new TestWebApplicationFactory();
        var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/auth/instagram/connect/start", new InstagramConnectRequest(InstagramPermission.BasicPermissions));
        Assert.Equal(System.Net.HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Instagram_status_returns_null_when_not_connected()
    {
        await using var factory = new TestWebApplicationFactory();
        var scope = factory.Services.CreateScope();
        var userManager = scope.ServiceProvider.GetRequiredService<Microsoft.AspNetCore.Identity.UserManager<InstaUp.Domain.Entities.Identity.AppUser>>();
        
        // Create test user
        var user = new InstaUp.Domain.Entities.Identity.AppUser
        {
            UserName = "test@example.com",
            Email = "test@example.com",
            FirstName = "Test",
            LastName = "User"
        };
        await userManager.CreateAsync(user, "Password123!");

        // Get JWT token
        var tokenService = scope.ServiceProvider.GetRequiredService<InstaUp.Application.Services.ITokenServices>();
        var token = tokenService.CreateAccessToken(900, user, ["Seller"]);

        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token.AccessToken);

        var response = await client.GetAsync("/api/auth/instagram/status");
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadAsStringAsync();
        Assert.Equal("null", result); // JSON null response
    }

    [Fact]
    public async Task Instagram_disconnect_requires_auth()
    {
        await using var factory = new TestWebApplicationFactory();
        var client = factory.CreateClient();

        var response = await client.PostAsync("/api/auth/instagram/disconnect", null);
        Assert.Equal(System.Net.HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Instagram_one_time_code_exchange_invalid_code_fails()
    {
        await using var factory = new TestWebApplicationFactory();
        var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/auth/instagram/connect/exchange", 
            new InstagramOneTimeCodeExchange("invalid_code", "invalid_state"));
        Assert.Equal(System.Net.HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Instagram_connect_with_basic_permissions_works()
    {
        await using var factory = new TestWebApplicationFactory();
        var scope = factory.Services.CreateScope();
        var userManager = scope.ServiceProvider.GetRequiredService<Microsoft.AspNetCore.Identity.UserManager<InstaUp.Domain.Entities.Identity.AppUser>>();
        
        // Create test user
        var user = new InstaUp.Domain.Entities.Identity.AppUser
        {
            UserName = "test@example.com",
            Email = "test@example.com",
            FirstName = "Test",
            LastName = "User"
        };
        await userManager.CreateAsync(user, "Password123!");
        await userManager.AddToRoleAsync(user, "Seller");

        // Get JWT token
        var tokenService = scope.ServiceProvider.GetRequiredService<InstaUp.Application.Services.ITokenServices>();
        var token = tokenService.CreateAccessToken(900, user, ["Seller"]);

        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token.AccessToken);

        // Test with basic permissions
        var response = await client.PostAsJsonAsync("/api/auth/instagram/connect/start", 
            new InstagramConnectRequest(InstagramPermission.BasicPermissions));
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<InstagramConnectRedirectResponse>();
        
        Assert.NotNull(result);
        Assert.Contains("instagram_basic", result.RedirectUrl);
        Assert.Contains("pages_manage_metadata", result.RedirectUrl);
        Assert.DoesNotContain("instagram_manage_messages", result.RedirectUrl);
    }

    [Fact]
    public async Task Instagram_access_token_not_exposed_in_redirect_response()
    {
        await using var factory = new TestWebApplicationFactory();
        var scope = factory.Services.CreateScope();
        var userManager = scope.ServiceProvider.GetRequiredService<Microsoft.AspNetCore.Identity.UserManager<InstaUp.Domain.Entities.Identity.AppUser>>();
        
        // Create test user
        var user = new InstaUp.Domain.Entities.Identity.AppUser
        {
            UserName = "test@example.com",
            Email = "test@example.com",
            FirstName = "Test",
            LastName = "User"
        };
        await userManager.CreateAsync(user, "Password123!");

        // Get JWT token
        var tokenService = scope.ServiceProvider.GetRequiredService<InstaUp.Application.Services.ITokenServices>();
        var token = tokenService.CreateAccessToken(900, user, ["Seller"]);

        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token.AccessToken);

        var response = await client.PostAsJsonAsync("/api/auth/instagram/connect/start", 
            new InstagramConnectRequest(InstagramPermission.BasicPermissions));
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<InstagramConnectRedirectResponse>();
        
        Assert.NotNull(result);
        Assert.DoesNotContain("access_token", result.RedirectUrl);
        Assert.DoesNotContain("client_secret", result.RedirectUrl);
        Assert.NotNull(result.OneTimeCode); // One-time code is present for mobile exchange
    }
}
