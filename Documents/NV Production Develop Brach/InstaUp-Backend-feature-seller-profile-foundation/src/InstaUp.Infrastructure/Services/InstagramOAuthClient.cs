using System.Text.Json;
using InstaUp.Application.Services;
using InstaUp.Contracts.Dto.Authorize;
using InstaUp.Infrastructure;

namespace InstaUp.Infrastructure.Services
{
    public class InstagramOAuthClient(HttpClient httpClient) : IInstagramOAuthClient
    {
        public async Task<InstagramTokenResponse> ExchangeCodeForTokenAsync(InstagramTokenRequest tokenRequest)
        {
            var formContent = new FormUrlEncodedContent(new[]
            {
                new KeyValuePair<string, string>("client_id", tokenRequest.ClientId),
                new KeyValuePair<string, string>("client_secret", tokenRequest.ClientSecret),
                new KeyValuePair<string, string>("grant_type", tokenRequest.GrantType),
                new KeyValuePair<string, string>("redirect_uri", tokenRequest.RedirectUri),
                new KeyValuePair<string, string>("code", tokenRequest.Code)
            });

            var response = await httpClient.PostAsync(Configuration.InstagramTokenUrl, formContent);
            response.EnsureSuccessStatusCode();

            var responseContent = await response.Content.ReadAsStringAsync();
            var tokenResponse = JsonSerializer.Deserialize<InstagramTokenResponse>(responseContent, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return tokenResponse ?? throw new InvalidOperationException("Failed to deserialize Instagram token response");
        }

        public async Task<InstagramBusinessUserInfo> GetUserInfoAsync(string accessToken)
        {
            var requestUrl = $"{Configuration.InstagramUserInfoUrl}?fields=id,username,account_type&access_token={accessToken}";
            
            var response = await httpClient.GetAsync(requestUrl);
            response.EnsureSuccessStatusCode();

            var responseContent = await response.Content.ReadAsStringAsync();
            var userInfo = JsonSerializer.Deserialize<InstagramBusinessUserInfo>(responseContent, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return userInfo ?? throw new InvalidOperationException("Failed to deserialize Instagram user info");
        }
    }
}
