using InstaUp.Contracts.Dto.Authorize;

namespace InstaUp.Application.Services
{
    public interface IInstagramOAuthClient
    {
        Task<InstagramTokenResponse> ExchangeCodeForTokenAsync(InstagramTokenRequest tokenRequest);
        Task<InstagramBusinessUserInfo> GetUserInfoAsync(string accessToken);
    }
}
