using System.Net;
using System.Net.Http.Json;
using InstaUp.Contracts.Dto.Authorize;
using InstaUp.IntegrationTests.Infrastructure;

namespace InstaUp.IntegrationTests;

public sealed class ErrorResponsesIntegrationTests
{
    [Fact]
    public async Task Invalid_login_does_not_return_stack_trace()
    {
        await using var factory = new TestWebApplicationFactory();
        var client = factory.CreateClient();

        var resp = await client.PostAsJsonAsync("/api/auth/login", new LoginDto("missing@test.local", "BadPass1", false));
        Assert.Equal(HttpStatusCode.Unauthorized, resp.StatusCode);

        var body = await resp.Content.ReadAsStringAsync();
        Assert.DoesNotContain("System.", body);
        Assert.DoesNotContain(" at ", body);
    }

    [Fact]
    public async Task Invalid_reset_code_does_not_return_stack_trace()
    {
        await using var factory = new TestWebApplicationFactory();
        var client = factory.CreateClient();

        var resp = await client.PostAsJsonAsync("/api/auth/reset-password", new ResetPasswordDto("missing@test.local", "000000", "NewPass1!", "NewPass1!"));
        Assert.Equal(HttpStatusCode.BadRequest, resp.StatusCode);

        var body = await resp.Content.ReadAsStringAsync();
        Assert.DoesNotContain("System.", body);
        Assert.DoesNotContain(" at ", body);
    }

    [Fact]
    public async Task Rate_limit_response_is_429()
    {
        await using var factory = new TestWebApplicationFactory();
        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Add("X-Test-Client", "rl-format");

        var dto = new ForgotPasswordDto("missing@test.local");

        HttpStatusCode? last = null;
        for (var i = 0; i < 4; i++)
        {
            var resp = await client.PostAsJsonAsync("/api/auth/forgot-password", dto);
            last = resp.StatusCode;
        }

        Assert.Equal(HttpStatusCode.TooManyRequests, last);
    }
}
