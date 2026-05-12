using System;
using System.Linq;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using InstaUp.Contracts.Dto.Authorize;
using InstaUp.Domain.Entities.Identity;
using InstaUp.Infrastructure;
using InstaUp.Infrastructure.Persistence;
using InstaUp.IntegrationTests.Infrastructure;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace InstaUp.IntegrationTests;

public sealed class AuthDbIntegrationTests
{
    [Fact]
    public async Task Register_duplicate_email_fails()
    {
        await using var factory = new CustomWebApplicationFactory<Program>();
        var client = factory.CreateClient();

        var dto1 = TestData.ValidRegister(email: "dup@test.local");
        var dto2 = TestData.ValidRegister(email: "dup@test.local");

        var r1 = await client.PostAsJsonAsync("/api/auth/register", dto1);
        var r2 = await client.PostAsJsonAsync("/api/auth/register", dto2);

        Assert.True(r1.IsSuccessStatusCode);
        Assert.False(r2.IsSuccessStatusCode);
    }

    [Fact]
    public async Task Register_duplicate_phone_fails()
    {
        await using var factory = new CustomWebApplicationFactory<Program>();
        var client = factory.CreateClient();

        var phone = "501234567";
        var dto1 = TestData.ValidRegister(phone: phone, email: "p1@test.local");
        var dto2 = TestData.ValidRegister(phone: phone, email: "p2@test.local");

        var r1 = await client.PostAsJsonAsync("/api/auth/register", dto1);
        var r2 = await client.PostAsJsonAsync("/api/auth/register", dto2);

        Assert.True(r1.IsSuccessStatusCode);
        Assert.False(r2.IsSuccessStatusCode);
    }

    [Fact]
    public async Task Register_persists_seller_role()
    {
        await using var factory = new CustomWebApplicationFactory<Program>();
        var client = factory.CreateClient();

        var dto = TestData.ValidRegister();
        var resp = await client.PostAsJsonAsync("/api/auth/register", dto);
        resp.EnsureSuccessStatusCode();

        using var scope = factory.Services.CreateScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
        var user = await userManager.FindByEmailAsync(dto.Email);
        Assert.NotNull(user);

        var roles = await userManager.GetRolesAsync(user!);
        Assert.Contains("Seller", roles);
    }

    [Fact]
    public async Task Login_stores_hashed_refresh_token_not_plaintext()
    {
        await using var factory = new CustomWebApplicationFactory<Program>();
        var client = factory.CreateClient();

        var reg = TestData.ValidRegister();
        var regResp = await client.PostAsJsonAsync("/api/auth/register", reg);
        regResp.EnsureSuccessStatusCode();

        using (var scope = factory.Services.CreateScope())
        {
            var userManager1 = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
            var user = await userManager1.FindByEmailAsync(reg.Email);
            Assert.NotNull(user);
            var token = await userManager1.GenerateEmailConfirmationTokenAsync(user!);
            var confirm = await userManager1.ConfirmEmailAsync(user!, token);
            Assert.True(confirm.Succeeded);
        }

        var login = TestData.ValidLogin(reg.Email);
        var loginResp = await client.PostAsJsonAsync("/api/auth/login", login);
        loginResp.EnsureSuccessStatusCode();

        var json = await loginResp.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(json);
        var refreshToken = doc.RootElement.GetProperty("refreshToken").GetString();
        Assert.False(string.IsNullOrWhiteSpace(refreshToken));

        using var scope2 = factory.Services.CreateScope();
        var userManager = scope2.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
        var userFromDb = await userManager.FindByEmailAsync(reg.Email);

        Assert.False(string.IsNullOrWhiteSpace(userFromDb.RefreshToken));
        Assert.NotEqual(refreshToken, userFromDb.RefreshToken);
        Assert.Equal(SecurityHelper.HashCode(refreshToken!), userFromDb.RefreshToken);
    }

    [Fact]
    public async Task Logout_revokes_refresh_token_in_db()
    {
        await using var factory = new CustomWebApplicationFactory<Program>();
        var client = factory.CreateClient();

        var reg = TestData.ValidRegister();
        var regResp = await client.PostAsJsonAsync("/api/auth/register", reg);
        regResp.EnsureSuccessStatusCode();

        string accessToken;
        using (var scope = factory.Services.CreateScope())
        {
            var userManager2 = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
            var user = await userManager2.FindByEmailAsync(reg.Email);
            Assert.NotNull(user);
            var token = await userManager2.GenerateEmailConfirmationTokenAsync(user!);
            var confirm = await userManager2.ConfirmEmailAsync(user!, token);
            Assert.True(confirm.Succeeded);
        }

        var loginResp = await client.PostAsJsonAsync("/api/auth/login", TestData.ValidLogin(reg.Email));
        loginResp.EnsureSuccessStatusCode();
        var loginJson = await loginResp.Content.ReadAsStringAsync();
        using (var doc = JsonDocument.Parse(loginJson))
        {
            accessToken = doc.RootElement.GetProperty("accessToken").GetString()!;
        }

        client.SetBearerToken(accessToken);
        var logoutResp = await client.PostAsJsonAsync("/api/auth/logout", new { });
        Assert.True(logoutResp.IsSuccessStatusCode);

        using var scope2 = factory.Services.CreateScope();
        var userManager = scope2.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
        var userFromDb = await userManager.FindByEmailAsync(reg.Email);

        Assert.True(string.IsNullOrWhiteSpace(userFromDb.RefreshToken));
    }

    [Fact]
    public async Task Reset_password_changes_password_hash_and_clears_refresh_token()
    {
        await using var factory = new CustomWebApplicationFactory<Program>();
        var client = factory.CreateClient();

        var reg = TestData.ValidRegister(email: "reset@test.local");
        var regResp = await client.PostAsJsonAsync("/api/auth/register", reg);
        regResp.EnsureSuccessStatusCode();

        string oldHash;
        using (var scope = factory.Services.CreateScope())
        {
            var userManager4 = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
            var user = await userManager4.FindByEmailAsync(reg.Email);
            Assert.NotNull(user);
            oldHash = user!.PasswordHash!;

            var token = await userManager4.GenerateEmailConfirmationTokenAsync(user);
            var confirm = await userManager4.ConfirmEmailAsync(user, token);
            Assert.True(confirm.Succeeded);

            var loginResp = await client.PostAsJsonAsync("/api/auth/login", TestData.ValidLogin(reg.Email));
            loginResp.EnsureSuccessStatusCode();

            user = await userManager4.FindByEmailAsync(reg.Email);
            Assert.False(string.IsNullOrWhiteSpace(user.RefreshToken));
        }

        var knownCode = "123456";
        using var cacheScope = factory.Services.CreateScope();
        var cache = cacheScope.ServiceProvider.GetRequiredService<FakeDistributedCache>();
        await cache.SetStringAsync("auth:reset:reset@test.local", SecurityHelper.HashCode(knownCode), new Microsoft.Extensions.Caching.Distributed.DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10)
        });

        var resetDto = new ResetPasswordDto(reg.Email, knownCode, "NewPass1!", "NewPass1!");
        var resetResp = await client.PostAsJsonAsync("/api/auth/reset-password", resetDto);

        Assert.Equal(HttpStatusCode.OK, resetResp.StatusCode);

        using var scope2 = factory.Services.CreateScope();
        var userManager3 = scope2.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
        var user2 = await userManager3.FindByEmailAsync(reg.Email);
        Assert.NotNull(user2);
        Assert.NotEqual(oldHash, user2!.PasswordHash);

        var userDb2 = await userManager3.FindByEmailAsync(reg.Email);
        Assert.True(string.IsNullOrWhiteSpace(userDb2.RefreshToken));
    }
}
