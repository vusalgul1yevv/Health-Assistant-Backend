using System;
using System.Net.Http.Json;
using InstaUp.Contracts.Dto.Verifcation;
using InstaUp.Domain.Entities.Identity;
using InstaUp.IntegrationTests.Infrastructure;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace InstaUp.IntegrationTests;

public sealed class AuthCacheIntegrationTests
{
    [Fact]
    public async Task Register_creates_otp_cache_entries_with_ttl()
    {
        await using var factory = new TestWebApplicationFactory();
        var client = factory.CreateClient();

        var dto = TestData.ValidRegister();
        var resp = await client.PostAsJsonAsync("/api/auth/register", dto);
        resp.EnsureSuccessStatusCode();

        using var scope = factory.Services.CreateScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
        var user = await userManager.FindByEmailAsync(dto.Email);
        Assert.NotNull(user);

        Assert.True(factory.Cache.TryGetAbsoluteExpirationUtc($"otp:code:{user!.Id}", out var otpExp));
        Assert.True(otpExp.HasValue);

        Assert.True(factory.Cache.TryGetAbsoluteExpirationUtc($"otp:cooldown:{user.Id}", out var cdExp));
        Assert.True(cdExp.HasValue);
    }

    [Fact]
    public async Task Otp_verify_removes_otp_cache_entry_after_success()
    {
        await using var factory = new TestWebApplicationFactory();
        var client = factory.CreateClient();

        var dto = TestData.ValidRegister();
        var resp = await client.PostAsJsonAsync("/api/auth/register", dto);
        resp.EnsureSuccessStatusCode();

        using var scope = factory.Services.CreateScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
        var otpService = scope.ServiceProvider.GetRequiredService<InstaUp.Application.Services.IOtpService>();

        var user = await userManager.FindByEmailAsync(dto.Email);
        Assert.NotNull(user);

        factory.TimeProvider.Advance(TimeSpan.FromSeconds(61));

        var otp = otpService.GenerateVerificationCode(6);
        await otpService.SaveVerificationCodeAsync(user!.Id, otp);

        await otpService.VerificationCodeAsync(new CreateVerifactionDto(user.Id, otp));

        Assert.False(factory.Cache.TryGetAbsoluteExpirationUtc($"otp:code:{user.Id}", out _));
    }

    [Fact]
    public async Task Otp_attempt_limit_increments_and_blocks_after_max_attempts()
    {
        await using var factory = new TestWebApplicationFactory();
        var client = factory.CreateClient();

        var dto = TestData.ValidRegister();
        var resp = await client.PostAsJsonAsync("/api/auth/register", dto);
        resp.EnsureSuccessStatusCode();

        using var scope = factory.Services.CreateScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
        var otpService = scope.ServiceProvider.GetRequiredService<InstaUp.Application.Services.IOtpService>();

        var user = await userManager.FindByEmailAsync(dto.Email);
        Assert.NotNull(user);

        factory.TimeProvider.Advance(TimeSpan.FromSeconds(61));

        var correctOtp = otpService.GenerateVerificationCode(6);
        await otpService.SaveVerificationCodeAsync(user!.Id, correctOtp);

        for (var i = 0; i < 5; i++)
        {
            await Assert.ThrowsAsync<InstaUp.Application.Validator.BadRequestException>(
                () => otpService.VerificationCodeAsync(new CreateVerifactionDto(user.Id, "000000")));
        }

        var ex = await Assert.ThrowsAsync<InstaUp.Application.Validator.BadRequestException>(
            () => otpService.VerificationCodeAsync(new CreateVerifactionDto(user.Id, "000000")));

        Assert.Contains("Həddindən artıq yanlış cəhd", ex.Message);
    }

    [Fact]
    public async Task Forgot_password_stores_reset_code_with_ttl_and_reset_removes_it()
    {
        await using var factory = new TestWebApplicationFactory();
        var client = factory.CreateClient();

        var dto = TestData.ValidRegister(email: "fp@test.local");
        var reg = await client.PostAsJsonAsync("/api/auth/register", dto);
        reg.EnsureSuccessStatusCode();

        using (var scope = factory.Services.CreateScope())
        {
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
            var user = await userManager.FindByEmailAsync(dto.Email);
            Assert.NotNull(user);
            var token = await userManager.GenerateEmailConfirmationTokenAsync(user!);
            await userManager.ConfirmEmailAsync(user!, token);
        }

        var forgot = await client.PostAsJsonAsync("/api/auth/forgot-password", new InstaUp.Contracts.Dto.Authorize.ForgotPasswordDto(dto.Email));
        forgot.EnsureSuccessStatusCode();

        Assert.True(factory.Cache.TryGetAbsoluteExpirationUtc("auth:reset:fp@test.local", out var exp));
        Assert.True(exp.HasValue);

        var known = "654321";
        await factory.Cache.SetStringAsync("auth:reset:fp@test.local", InstaUp.Infrastructure.SecurityHelper.HashCode(known), new Microsoft.Extensions.Caching.Distributed.DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10)
        });

        var reset = await client.PostAsJsonAsync("/api/auth/reset-password", new InstaUp.Contracts.Dto.Authorize.ResetPasswordDto(dto.Email, known, "NewPass1!", "NewPass1!"));
        reset.EnsureSuccessStatusCode();

        Assert.False(factory.Cache.TryGetAbsoluteExpirationUtc("auth:reset:fp@test.local", out _));
    }
}
