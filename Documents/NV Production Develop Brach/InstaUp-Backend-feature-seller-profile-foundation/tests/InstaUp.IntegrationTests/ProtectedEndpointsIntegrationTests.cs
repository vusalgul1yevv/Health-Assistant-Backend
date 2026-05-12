using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using InstaUp.Domain.Entities.Enum;
using InstaUp.Domain.Entities.Identity;
using InstaUp.IntegrationTests.Infrastructure;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace InstaUp.IntegrationTests;

public sealed class ProtectedEndpointsIntegrationTests
{
    [Fact]
    public async Task Protected_endpoint_without_token_returns_401()
    {
        await using var factory = new TestWebApplicationFactory();
        var client = factory.CreateClient();

        var resp = await client.GetAsync("/api/users/profile");
        Assert.Equal(HttpStatusCode.Unauthorized, resp.StatusCode);
    }

    [Fact]
    public async Task Seller_token_can_access_seller_endpoint_but_forbidden_for_admin()
    {
        await using var factory = new TestWebApplicationFactory();
        var client = factory.CreateClient();

        var token = await CreateAndLoginUserAsync(factory, client, role: nameof(RoleModel.Seller));
        client.SetBearerToken(token);

        var sellerResp = await client.GetAsync("/api/users/seller-only");
        Assert.Equal(HttpStatusCode.OK, sellerResp.StatusCode);

        var adminResp = await client.GetAsync("/api/users/admin-only");
        Assert.Equal(HttpStatusCode.Forbidden, adminResp.StatusCode);
    }

    [Fact]
    public async Task Admin_token_can_access_admin_endpoint()
    {
        await using var factory = new TestWebApplicationFactory();
        var client = factory.CreateClient();

        var token = await CreateAndLoginUserAsync(factory, client, role: nameof(RoleModel.Admin));
        client.SetBearerToken(token);

        var resp = await client.GetAsync("/api/users/admin-only");
        Assert.Equal(HttpStatusCode.OK, resp.StatusCode);
    }

    [Fact]
    public async Task Malformed_token_returns_401()
    {
        await using var factory = new TestWebApplicationFactory();
        var client = factory.CreateClient();

        client.SetBearerToken("not-a-jwt");
        var resp = await client.GetAsync("/api/users/profile");
        Assert.Equal(HttpStatusCode.Unauthorized, resp.StatusCode);
    }

    private static async Task<string> CreateAndLoginUserAsync(TestWebApplicationFactory factory, HttpClient client, string role)
    {
        var reg = TestData.ValidRegister();
        var regResp = await client.PostAsJsonAsync("/api/auth/register", reg);
        regResp.EnsureSuccessStatusCode();

        using (var scope = factory.Services.CreateScope())
        {
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
            var user = await userManager.FindByEmailAsync(reg.Email);
            Assert.NotNull(user);

            var token = await userManager.GenerateEmailConfirmationTokenAsync(user!);
            var confirm = await userManager.ConfirmEmailAsync(user!, token);
            Assert.True(confirm.Succeeded);

            var roles = await userManager.GetRolesAsync(user!);
            var remove = await userManager.RemoveFromRolesAsync(user!, roles);
            Assert.True(remove.Succeeded);
            var add = await userManager.AddToRoleAsync(user!, role);
            Assert.True(add.Succeeded);
        }

        var loginResp = await client.PostAsJsonAsync("/api/auth/login", TestData.ValidLogin(reg.Email));
        loginResp.EnsureSuccessStatusCode();

        var json = await loginResp.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(json);
        return doc.RootElement.GetProperty("accessToken").GetString()!;
    }
}
