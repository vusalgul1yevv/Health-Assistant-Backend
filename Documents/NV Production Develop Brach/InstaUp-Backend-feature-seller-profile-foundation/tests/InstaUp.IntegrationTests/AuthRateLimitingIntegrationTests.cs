using System.Net;
using System.Net.Http.Json;
using InstaUp.Contracts.Dto.Authorize;
using InstaUp.IntegrationTests.Infrastructure;

namespace InstaUp.IntegrationTests;

public sealed class AuthRateLimitingIntegrationTests
{
    [Fact]
    public async Task Login_rate_limit_exceeded_returns_429()
    {
        await using var factory = new TestWebApplicationFactory();
        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Add("X-Test-Client", "rl-login");

        var dto = new LoginDto("missing@test.local", "BadPass1", false);

        HttpStatusCode? last = null;
        for (var i = 0; i < 4; i++)
        {
            var resp = await client.PostAsJsonAsync("/api/auth/login", dto);
            last = resp.StatusCode;
        }

        Assert.Equal(HttpStatusCode.TooManyRequests, last);
    }

    [Fact]
    public async Task Register_rate_limit_exceeded_returns_429()
    {
        await using var factory = new TestWebApplicationFactory();
        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Add("X-Test-Client", "rl-register");

        HttpStatusCode? last = null;
        for (var i = 0; i < 4; i++)
        {
            var dto = TestData.ValidRegister();
            var resp = await client.PostAsJsonAsync("/api/auth/register", dto);
            last = resp.StatusCode;
        }

        Assert.Equal(HttpStatusCode.TooManyRequests, last);
    }

    [Fact]
    public async Task Forgot_password_rate_limit_exceeded_returns_429()
    {
        await using var factory = new TestWebApplicationFactory();
        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Add("X-Test-Client", "rl-forgot");

        var dto = new ForgotPasswordDto("missing@test.local");

        HttpStatusCode? last = null;
        for (var i = 0; i < 4; i++)
        {
            var resp = await client.PostAsJsonAsync("/api/auth/forgot-password", dto);
            last = resp.StatusCode;
        }

        Assert.Equal(HttpStatusCode.TooManyRequests, last);
    }

    [Fact]
    public async Task Reset_password_rate_limit_exceeded_returns_429()
    {
        await using var factory = new TestWebApplicationFactory();
        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Add("X-Test-Client", "rl-reset");

        var dto = new ResetPasswordDto("missing@test.local", "000000", "NewPass1!", "NewPass1!");

        HttpStatusCode? last = null;
        for (var i = 0; i < 4; i++)
        {
            var resp = await client.PostAsJsonAsync("/api/auth/reset-password", dto);
            last = resp.StatusCode;
        }

        Assert.Equal(HttpStatusCode.TooManyRequests, last);
    }
}
