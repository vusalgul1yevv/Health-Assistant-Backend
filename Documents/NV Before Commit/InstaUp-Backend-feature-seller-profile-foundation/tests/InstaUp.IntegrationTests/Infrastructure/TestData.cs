using System;
using InstaUp.Contracts.Dto.Authorize;

namespace InstaUp.IntegrationTests.Infrastructure;

public static class TestData
{
    public static RegisterDto ValidRegister(string? email = null, string? phone = null)
    {
        var unique = Guid.NewGuid().ToString("N");
        return new RegisterDto(
            FirstName: "Test",
            LastName: "User",
            Email: email ?? $"user_{unique}@test.local",
            PhoneNumber: phone ?? $"50{unique[..7]}",
            Code: "+994",
            Password: "TestPass1",
            ConfirmPassword: "TestPass1",
            TermsAccepted: true,
            BrithDate: DateTime.UtcNow.AddYears(-20)
        );
    }

    public static LoginDto ValidLogin(string email, string password = "TestPass1")
        => new(email, password, false);
}
