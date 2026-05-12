using InstaUp.Contracts.Dto.Authorize;

namespace InstaUp.Application.Services
{
    public interface IInstagramOAuthService
    {
        Task<InstagramConnectRedirectResponse> GenerateConnectUrlAsync(string userId, InstagramConnectRequest request);
        Task<InstagramConnectResult> HandleConnectCallbackAsync(InstagramConnectCallbackRequest request);
        Task<InstagramConnectResult> ExchangeOneTimeCodeAsync(InstagramOneTimeCodeExchange exchange);
        Task<bool> DisconnectInstagramAsync(string userId);
        Task<InstagramConnectResult?> GetInstagramStatusAsync(string userId);
    }
}
