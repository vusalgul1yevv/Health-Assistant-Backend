namespace InstaUp.Contracts.Dto.Authorize
{
    public record ForgotPasswordDto(string Email);
    public record ResetPasswordDto(string Email, string Code, string NewPassword, string ConfirmPassword);
}
