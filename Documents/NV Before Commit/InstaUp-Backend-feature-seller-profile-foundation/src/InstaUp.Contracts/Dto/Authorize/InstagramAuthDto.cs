namespace InstaUp.Contracts.Dto.Authorize
{
    public record InstagramConnectRedirectResponse(
        string RedirectUrl,
        string State,
        string OneTimeCode // For mobile/frontend exchange
    );

    public record InstagramConnectCallbackRequest(
        string? Code,
        string? State,
        string? Error,
        string? ErrorDescription
    );

    public record InstagramBusinessUserInfo(
        string Id,
        string Username,
        string AccountType,
        string[] GrantedPermissions
    );

    public record InstagramTokenRequest(
        string ClientId,
        string ClientSecret,
        string GrantType,
        string RedirectUri,
        string Code
    );

    public record InstagramTokenResponse(
        string AccessToken,
        string TokenType,
        long ExpiresIn,
        string[] GrantedPermissions
    );

    public record InstagramConnectRequest(
        string[] RequiredPermissions,
        string? FacebookPageId = null
    );

    public record InstagramConnectResult(
        bool Connected,
        string InstagramId,
        string InstagramUsername,
        string AccountType,
        string[] GrantedPermissions,
        string? FacebookPageId = null,
        string TokenStatus = "active"
    );

    public record InstagramOneTimeCodeExchange(
        string OneTimeCode,
        string State
    );
}
